using RiverLi.Blog.Services.Consul.Domain.Aggregates;

namespace RiverLi.Blog.Services.Consul.Domain.Interfaces;

/// <summary>
/// 配置组仓储接口
/// </summary>
public interface IConfigGroupRepository
{
    Task<ConfigGroup?> GetByNameAsync(string groupName, string environment, CancellationToken ct = default);
    Task<List<ConfigGroup>> GetAllAsync(string environment, CancellationToken ct = default);
    Task<ConfigGroup> SaveAsync(ConfigGroup group, CancellationToken ct = default);
    Task<bool> DeleteAsync(string groupName, string environment, CancellationToken ct = default);
}
