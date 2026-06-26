using Consul;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using RiverLi.Blog.Services.Consul.Application.Common.Interfaces;
using RiverLi.Blog.Services.Consul.Domain.Interfaces;
using RiverLi.Blog.Services.Consul.Infrastructure.Consul;

namespace RiverLi.Blog.Services.Consul.Infrastructure.Extensions;

public static class ConsulServiceCollectionExtensions
{
    /// <summary>
    /// 注册 Consul 配置管理相关服务
    /// </summary>
    public static IServiceCollection AddConsulServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var consulSection = configuration.GetSection(ConsulOptions.SectionName);
        services.Configure<ConsulOptions>(opts =>
        {
            opts.Address = consulSection[nameof(ConsulOptions.Address)] ?? opts.Address;
            opts.Datacenter = consulSection[nameof(ConsulOptions.Datacenter)];
            opts.Token = consulSection[nameof(ConsulOptions.Token)];
            opts.KeyPrefix = consulSection[nameof(ConsulOptions.KeyPrefix)] ?? opts.KeyPrefix;
        });

        services.AddSingleton<IConsulClient>(sp =>
        {
            var opts = sp.GetRequiredService<IOptions<ConsulOptions>>().Value;
            return new ConsulClient(cfg =>
            {
                cfg.Address = new Uri(opts.Address);
                if (!string.IsNullOrEmpty(opts.Datacenter))
                    cfg.Datacenter = opts.Datacenter;
                if (!string.IsNullOrEmpty(opts.Token))
                    cfg.Token = opts.Token;
            });
        });

        services.AddSingleton<IConsulClientWrapper, ConsulClientWrapper>();
        services.AddScoped<IConfigItemRepository, ConsulConfigItemRepository>();
        services.AddScoped<IConfigGroupRepository, ConsulConfigGroupRepository>();

        return services;
    }
}
