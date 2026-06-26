using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using RiverLi.Blog.Services.Consul.Application.Common.Interfaces;
using RiverLi.Blog.Services.Consul.Domain.Aggregates;
using RiverLi.Blog.Services.Consul.Domain.Enum;
using RiverLi.Blog.Services.Consul.Domain.Interfaces;

namespace RiverLi.Blog.Services.Consul.Infrastructure.Consul;

public class ConsulConfigItemRepository : IConfigItemRepository
{
    private readonly IConsulClientWrapper _consul;
    private readonly ILogger<ConsulConfigItemRepository> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    // 元数据 key 后缀
    private const string MetaSuffix = "__meta";

    public ConsulConfigItemRepository(IConsulClientWrapper consul, ILogger<ConsulConfigItemRepository> logger)
    {
        _consul = consul;
        _logger = logger;
    }

    public async Task<ConfigItem?> GetByKeyAsync(string fullKeyPath, CancellationToken ct = default)
    {
        var entry = await _consul.GetAsync(fullKeyPath, ct);
        if (entry == null) return null;

        var value = Encoding.UTF8.GetString(entry.Value);
        var metaEntry = await _consul.GetAsync(fullKeyPath + MetaSuffix, ct);

        ConfigValueType valueType = ConfigValueType.String;
        string? description = null;
        ConfigScope scope = ConfigScope.Common;
        string? serviceName = null;
        string environment = "dev";

        if (metaEntry != null)
        {
            var meta = JsonSerializer.Deserialize<ConfigItemMeta>(Encoding.UTF8.GetString(metaEntry.Value), JsonOptions);
            if (meta != null)
            {
                valueType = meta.ValueType;
                description = meta.Description;
                scope = meta.Scope;
                serviceName = meta.ServiceName;
                environment = meta.Environment;
            }
        }

        var item = ConfigItem.Create(fullKeyPath, value, valueType, environment, scope, serviceName, description);
        item.SetModifyIndex(entry.ModifyIndex);
        return item;
    }

    public async Task<List<ConfigItem>> GetByPrefixAsync(string prefix, CancellationToken ct = default)
    {
        var entries = await _consul.GetByPrefixAsync(prefix, ct);
        var items = new List<ConfigItem>();

        foreach (var entry in entries)
        {
            // 跳过元数据 key
            if (entry.Key.EndsWith(MetaSuffix)) continue;

            var value = Encoding.UTF8.GetString(entry.Value);
            var metaEntry = entries.FirstOrDefault(e => e.Key == entry.Key + MetaSuffix);

            ConfigValueType valueType = ConfigValueType.String;
            string? description = null;
            ConfigScope scope = ConfigScope.Common;
            string? serviceName = null;
            string environment = "dev";

            if (metaEntry != null)
            {
                var meta = JsonSerializer.Deserialize<ConfigItemMeta>(Encoding.UTF8.GetString(metaEntry.Value), JsonOptions);
                if (meta != null)
                {
                    valueType = meta.ValueType;
                    description = meta.Description;
                    scope = meta.Scope;
                    serviceName = meta.ServiceName;
                    environment = meta.Environment;
                }
            }

            var item = ConfigItem.Create(entry.Key, value, valueType, environment, scope, serviceName, description);
            item.SetModifyIndex(entry.ModifyIndex);
            items.Add(item);
        }

        return items;
    }

    public async Task<ConfigItem> UpsertAsync(ConfigItem item, CancellationToken ct = default)
    {
        var valueBytes = Encoding.UTF8.GetBytes(item.Value);
        var newIndex = await _consul.PutAsync(item.Key, valueBytes, item.ModifyIndex > 0 ? item.ModifyIndex : null, ct);

        // 写入元数据
        var meta = new ConfigItemMeta
        {
            ValueType = item.ValueType,
            Description = item.Description,
            Scope = item.Scope,
            ServiceName = item.ServiceName,
            Environment = item.Environment
        };
        var metaBytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(meta, JsonOptions));
        await _consul.PutAsync(item.Key + MetaSuffix, metaBytes, ct: ct);

        item.SetModifyIndex(newIndex);
        _logger.LogInformation("配置项已保存: {Key}", item.Key);
        return item;
    }

    public async Task<bool> DeleteAsync(string fullKeyPath, CancellationToken ct = default)
    {
        var deleted = await _consul.DeleteAsync(fullKeyPath, ct);
        if (deleted)
        {
            await _consul.DeleteAsync(fullKeyPath + MetaSuffix, ct);
            _logger.LogInformation("配置项已删除: {Key}", fullKeyPath);
        }
        return deleted;
    }

    public async Task<bool> DeleteByPrefixAsync(string prefix, CancellationToken ct = default)
    {
        var deleted = await _consul.DeleteByPrefixAsync(prefix, ct);
        if (deleted)
            _logger.LogInformation("配置项已按前缀删除: {Prefix}", prefix);
        return deleted;
    }

    public async Task<List<string>> GetKeysByPrefixAsync(string prefix, CancellationToken ct = default)
    {
        var keys = await _consul.GetKeysByPrefixAsync(prefix, ct);
        return keys.Where(k => !k.EndsWith(MetaSuffix)).ToList();
    }

    /// <summary>
    /// Consul KV 元数据结构
    /// </summary>
    private class ConfigItemMeta
    {
        public ConfigValueType ValueType { get; set; }
        public string? Description { get; set; }
        public ConfigScope Scope { get; set; }
        public string? ServiceName { get; set; }
        public string Environment { get; set; } = "dev";
    }
}
