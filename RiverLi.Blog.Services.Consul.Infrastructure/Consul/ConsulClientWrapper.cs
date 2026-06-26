using System.Text;
using Consul;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RiverLi.Blog.Services.Consul.Application.Common.Interfaces;

namespace RiverLi.Blog.Services.Consul.Infrastructure.Consul;

public class ConsulClientWrapper : IConsulClientWrapper, IDisposable
{
    private readonly IConsulClient _client;
    private readonly ConsulOptions _options;
    private readonly ILogger<ConsulClientWrapper> _logger;

    public ConsulClientWrapper(IOptions<ConsulOptions> options, ILogger<ConsulClientWrapper> logger)
    {
        _options = options.Value;
        _logger = logger;
        _client = new ConsulClient(cfg =>
        {
            cfg.Address = new Uri(_options.Address);
            if (!string.IsNullOrEmpty(_options.Datacenter))
                cfg.Datacenter = _options.Datacenter;
            if (!string.IsNullOrEmpty(_options.Token))
                cfg.Token = _options.Token;
        });
    }

    private string PrefixKey(string key) => $"{_options.KeyPrefix}{key}";
    private string StripPrefix(string key) => key.StartsWith(_options.KeyPrefix)
        ? key[_options.KeyPrefix.Length..]
        : key;

    public async Task<string?> GetRawValueAsync(string key, CancellationToken ct = default)
    {
        var result = await _client.KV.Get(PrefixKey(key), ct);
        if (result?.Response?.Value == null) return null;
        return Encoding.UTF8.GetString(result.Response.Value);
    }

    public async Task<ConsulKvEntry?> GetAsync(string key, CancellationToken ct = default)
    {
        var result = await _client.KV.Get(PrefixKey(key), ct);
        if (result?.Response == null) return null;
        return new ConsulKvEntry(
            StripPrefix(result.Response.Key),
            result.Response.Value ?? [],
            result.Response.ModifyIndex,
            result.Response.CreateIndex);
    }

    public async Task<List<ConsulKvEntry>> GetByPrefixAsync(string prefix, CancellationToken ct = default)
    {
        var result = await _client.KV.List(PrefixKey(prefix), ct);
        if (result?.Response == null) return [];

        return result.Response
            .Where(kv => kv.Value != null)
            .Select(kv => new ConsulKvEntry(
                StripPrefix(kv.Key),
                kv.Value ?? [],
                kv.ModifyIndex,
                kv.CreateIndex))
            .ToList();
    }

    public async Task<ulong> PutAsync(string key, byte[] value, ulong? modifyIndex = null, CancellationToken ct = default)
    {
        var kvPair = new KVPair(PrefixKey(key))
        {
            Value = value
        };

        if (modifyIndex.HasValue)
            kvPair.ModifyIndex = modifyIndex.Value;

        var result = await _client.KV.Put(kvPair, ct);
        if (result?.Response == true)
        {
            _logger.LogDebug("Consul KV 写入成功: {Key}", key);
            // 查询获取最新的 ModifyIndex
            var updated = await _client.KV.Get(PrefixKey(key), ct);
            return updated?.Response?.ModifyIndex ?? 0;
        }

        throw new InvalidOperationException($"Consul KV 写入失败: {key}");
    }

    public async Task<bool> DeleteAsync(string key, CancellationToken ct = default)
    {
        var result = await _client.KV.Delete(PrefixKey(key), ct);
        return result?.Response == true;
    }

    public async Task<bool> DeleteByPrefixAsync(string prefix, CancellationToken ct = default)
    {
        var result = await _client.KV.DeleteTree(PrefixKey(prefix), ct);
        return result?.Response == true;
    }

    public async Task<List<string>> GetKeysByPrefixAsync(string prefix, CancellationToken ct = default)
    {
        var result = await _client.KV.Keys(PrefixKey(prefix), ct);
        if (result?.Response == null) return [];
        return result.Response.Select(StripPrefix).ToList();
    }

    public async Task<string?> GetLeaderAsync(CancellationToken ct = default)
    {
        var result = await _client.Status.Leader(ct);
        return result;
    }

    public void Dispose()
    {
        _client.Dispose();
    }
}
