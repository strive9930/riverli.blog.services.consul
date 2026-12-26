using Consul;
using FluentValidation;
using RiverLi.Blog.Infrastructure.Shared.Extensions;
using RiverLi.Blog.Infrastructure.Shared.OpenApi;
using RiverLi.Blog.Services.Consul.Api.Controllers;
using RiverLi.Blog.Services.Consul.Application.Features.ConfigItems.Commands;
using RiverLi.Blog.Services.Consul.Infrastructure.Consul;
using RiverLi.Blog.Services.Consul.Infrastructure.Extensions;

namespace RiverLi.Blog.Services.Consul.Api;

public class  Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // ==========================================
        // 0. 自动启动 Consul Agent
        // ==========================================
        var consulAgentOptions = new ConsulAgentOptions();
        builder.Configuration.GetSection(ConsulAgentOptions.SectionName).Bind(consulAgentOptions);

        ConsulAgentManager? consulAgent = null;
        try
        {
            consulAgent = new ConsulAgentManager(consulAgentOptions,
                LoggerFactory.Create(b => b.AddConsole().SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Debug)).CreateLogger<ConsulAgentManager>());
            consulAgent.Start();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ConsulAgent] 自动启动失败: {ex.Message}");
        }

        // ==========================================
        // 1. 共享基建注入
        // ==========================================

        builder.Services.AddLoggingSupport(builder.Configuration, "ConsulService");
        builder.Services.AddRiverTracing("RiverLi.ConsulService");

        builder.Services.AddInfrastructureSharedServices(options =>
        {
            options.EnableGlobalExceptionHandler = true;
            options.EnableCors = true;
            options.AllowedOrigins = ["http://localhost:5000", "http://localhost:3000", "http://localhost:5173"];

            options.EnableOpenApiDocumentation = true;
            options.ScalarTitle = "RiverLi Blog Consul 配置中心 API";
            options.ScalarVersion = "v1";
            options.ScalarDescription = "Consul KV 配置管理微服务接口";
        });

        builder.Services.AddHealthCheckSupport(builder.Configuration);
        builder.Services.AddApiSelfReporting();

        builder.Services.AddRouting(options => options.LowercaseUrls = true);
        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();

        // ==========================================
        // 2. 业务专属注入
        // ==========================================

        // Consul 服务注册
        builder.Services.AddConsulServices(builder.Configuration);

        // MediatR + CQRS
        builder.Services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(CreateConfigItemHandler).Assembly);
            // 校验管道：此前只注册校验器未挂管道，校验不执行（2026-12-27 补齐）
            cfg.AddOpenBehavior(typeof(RiverLi.Blog.Services.Consul.Application.Common.Behaviors.ValidationBehavior<,>));
        });

        // FluentValidation 自动扫描注册
        builder.Services.AddValidatorsFromAssemblyContaining<CreateConfigItemCommandValidator>();

        // JWT 认证
        builder.Services.AddRiverJwtAuthentication(builder.Configuration);
        builder.Services.AddAuthorization();

        // Consul 健康检查
        builder.Services.AddHealthChecks()
            .AddCheck<ConsulHealthCheck>("consul", tags: ["consul"]);

        // ==========================================
        // 3. 中间件管道
        // ==========================================
        var app = builder.Build();

        // 服务自注册到 Consul（通过 Agent API，不依赖配置管理 API）
        IConsulClient? consulClient = null;
        try
        {
            consulClient = app.Services.GetRequiredService<IConsulClient>();
            await consulClient.Agent.ServiceRegister(new AgentServiceRegistration
            {
                ID = "consul-config-service-5050",
                Name = "consul-config-service",
                Address = "localhost",
                Port = 5050,
                Check = new AgentServiceCheck
                {
                    HTTP = "http://localhost:5050/health",
                    Interval = TimeSpan.FromSeconds(10),
                    Timeout = TimeSpan.FromSeconds(5),
                    DeregisterCriticalServiceAfter = TimeSpan.FromMinutes(1)
                }
            });
        }
        catch (Exception ex)
        {
            var logger = app.Services.GetRequiredService<ILogger<Program>>();
            logger.LogWarning(ex, "Consul 服务自注册失败，Consul 可能未启动");
        }

        // 停止时反注册
        app.Lifetime.ApplicationStopping.Register(() =>
        {
            try
            {
                if (consulClient != null)
                    consulClient.Agent.ServiceDeregister("consul-config-service-5050").GetAwaiter().GetResult();
            }
            catch
            {
                // best effort on shutdown
            }

            consulAgent?.Stop();
        });

        app.UseInfrastructureSharedMiddlewares();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();

        app.MapInfrastructureSharedEndpoints(options =>
        {
            options.EnableOpenApiDocumentation = app.Environment.IsDevelopment();
            options.ScalarTitle = "RiverLi Blog Consul 配置中心 API";
        });

        await app.RunAsync();
    }
}
