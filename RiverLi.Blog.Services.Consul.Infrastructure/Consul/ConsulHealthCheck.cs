using Microsoft.Extensions.Diagnostics.HealthChecks;
using RiverLi.Blog.Services.Consul.Application.Common.Interfaces;

namespace RiverLi.Blog.Services.Consul.Infrastructure.Consul;

/// <summary>
/// Consul 连接健康检查
/// </summary>
public class ConsulHealthCheck : IHealthCheck
{
    private readonly IConsulClientWrapper _consul;

    public ConsulHealthCheck(IConsulClientWrapper consul)
    {
        _consul = consul;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var leader = await _consul.GetLeaderAsync(cancellationToken);
            if (!string.IsNullOrEmpty(leader))
            {
                return HealthCheckResult.Healthy($"Consul 集群 Leader: {leader}");
            }

            return HealthCheckResult.Degraded("Consul 集群无 Leader");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("Consul 连接失败", ex);
        }
    }
}
