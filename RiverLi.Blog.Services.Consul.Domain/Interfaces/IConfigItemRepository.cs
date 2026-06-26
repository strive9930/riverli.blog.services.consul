using RiverLi.Blog.Services.Consul.Domain.Aggregates;

namespace RiverLi.Blog.Services.Consul.Domain.Interfaces;

/// <summary>
/// 配置项仓储接口（Consul KV 实现）
/// </summary>
public interface IConfigItemRepository
{
    Task<ConfigItem?> GetByKeyAsync(string fullKeyPath, CancellationToken ct = default);
    Task<List<ConfigItem>> GetByPrefixAsync(string prefix, CancellationToken ct = default);
    Task<ConfigItem> UpsertAsync(ConfigItem item, CancellationToken ct = default);
    Task<bool> DeleteAsync(string fullKeyPath, CancellationToken ct = default);
    Task<bool> DeleteByPrefixAsync(string prefix, CancellationToken ct = default);
    Task<List<string>> GetKeysByPrefixAsync(string prefix, CancellationToken ct = default);
}
