using RiverLi.Blog.Services.Consul.Domain.Aggregates;

namespace RiverLi.Blog.Services.Consul.Application.Common.Interfaces;

/// <summary>
/// Consul 客户端抽象接口
/// </summary>
public interface IConsulClientWrapper
{
    Task<string?> GetRawValueAsync(string key, CancellationToken ct = default);
    Task<ConsulKvEntry?> GetAsync(string key, CancellationToken ct = default);
    Task<List<ConsulKvEntry>> GetByPrefixAsync(string prefix, CancellationToken ct = default);
    Task<ulong> PutAsync(string key, byte[] value, ulong? modifyIndex = null, CancellationToken ct = default);
    Task<bool> DeleteAsync(string key, CancellationToken ct = default);
    Task<bool> DeleteByPrefixAsync(string prefix, CancellationToken ct = default);
    Task<List<string>> GetKeysByPrefixAsync(string prefix, CancellationToken ct = default);
    Task<string?> GetLeaderAsync(CancellationToken ct = default);
}

/// <summary>
/// Consul KV 条目封装
/// </summary>
public record ConsulKvEntry(
    string Key,
    byte[] Value,
    ulong ModifyIndex,
    ulong CreateIndex);
