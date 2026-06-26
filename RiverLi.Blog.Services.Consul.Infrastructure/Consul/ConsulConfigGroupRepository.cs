using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using RiverLi.Blog.Services.Consul.Application.Common.Interfaces;
using RiverLi.Blog.Services.Consul.Domain.Aggregates;
using RiverLi.Blog.Services.Consul.Domain.Enum;
using RiverLi.Blog.Services.Consul.Domain.Interfaces;

namespace RiverLi.Blog.Services.Consul.Infrastructure.Consul;

public class ConsulConfigGroupRepository : IConfigGroupRepository
{
    private readonly IConsulClientWrapper _consul;
    private readonly ILogger<ConsulConfigGroupRepository> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    /// <summary>
    /// 配置组存储路径: {env}/_meta/groups/{groupName}
    /// </summary>
    private static string GroupKey(string environment, string groupName) =>
        $"{environment}/_meta/groups/{groupName}";

    public ConsulConfigGroupRepository(IConsulClientWrapper consul, ILogger<ConsulConfigGroupRepository> logger)
    {
        _consul = consul;
        _logger = logger;
    }

    public async Task<ConfigGroup?> GetByNameAsync(string groupName, string environment, CancellationToken ct = default)
    {
        var entry = await _consul.GetAsync(GroupKey(environment, groupName), ct);
        if (entry == null) return null;

        return JsonSerializer.Deserialize<ConfigGroupData>(Encoding.UTF8.GetString(entry.Value), JsonOptions)?.ToDomain();
    }

    public async Task<List<ConfigGroup>> GetAllAsync(string environment, CancellationToken ct = default)
    {
        var prefix = $"{environment}/_meta/groups/";
        var entries = await _consul.GetByPrefixAsync(prefix, ct);

        return entries
            .Select(e => JsonSerializer.Deserialize<ConfigGroupData>(Encoding.UTF8.GetString(e.Value), JsonOptions)?.ToDomain())
            .Where(g => g != null)
            .Cast<ConfigGroup>()
            .ToList();
    }

    public async Task<ConfigGroup> SaveAsync(ConfigGroup group, CancellationToken ct = default)
    {
        var data = ConfigGroupData.FromDomain(group);
        var bytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(data, JsonOptions));
        await _consul.PutAsync(GroupKey(group.Environment, group.GroupName), bytes, ct: ct);
        _logger.LogInformation("配置组已保存: {GroupName} (env: {Environment})", group.GroupName, group.Environment);
        return group;
    }

    public async Task<bool> DeleteAsync(string groupName, string environment, CancellationToken ct = default)
    {
        var deleted = await _consul.DeleteAsync(GroupKey(environment, groupName), ct);
        if (deleted)
            _logger.LogInformation("配置组已删除: {GroupName} (env: {Environment})", groupName, environment);
        return deleted;
    }

    /// <summary>
    /// 持久化到 Consul KV 的数据结构
    /// </summary>
    private class ConfigGroupData
    {
        public string GroupName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Environment { get; set; } = "dev";
        public ConfigScope Scope { get; set; }
        public string? ServiceName { get; set; }
        public List<string> KeyPrefixes { get; set; } = [];
        public DateTime CreateTime { get; set; }
        public DateTime UpdateTime { get; set; }

        public static ConfigGroupData FromDomain(ConfigGroup g) => new()
        {
            GroupName = g.GroupName,
            Description = g.Description,
            Environment = g.Environment,
            Scope = g.Scope,
            ServiceName = g.ServiceName,
            KeyPrefixes = g.KeyPrefixes,
            CreateTime = g.CreateTime,
            UpdateTime = g.UpdateTime
        };

        public ConfigGroup ToDomain() => ConfigGroup.Create(
            GroupName, Environment, Scope, ServiceName, Description, KeyPrefixes);
    }
}
