using RiverLi.Blog.Services.Consul.Domain.Enum;

namespace RiverLi.Blog.Services.Consul.Domain.Aggregates;

/// <summary>
/// 配置组聚合根，用于逻辑分组管理配置项
/// </summary>
public class ConfigGroup
{
    public string GroupName { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public string Environment { get; private set; } = "dev";
    public ConfigScope Scope { get; private set; }
    public string? ServiceName { get; private set; }
    public List<string> KeyPrefixes { get; private set; } = [];
    public DateTime CreateTime { get; private set; }
    public DateTime UpdateTime { get; private set; }

    private ConfigGroup() { }

    public static ConfigGroup Create(
        string groupName,
        string environment,
        ConfigScope scope,
        string? serviceName = null,
        string? description = null,
        List<string>? keyPrefixes = null)
    {
        return new ConfigGroup
        {
            GroupName = groupName,
            Environment = environment,
            Scope = scope,
            ServiceName = serviceName,
            Description = description,
            KeyPrefixes = keyPrefixes ?? [],
            CreateTime = DateTime.UtcNow,
            UpdateTime = DateTime.UtcNow
        };
    }

    public void UpdateDescription(string? description)
    {
        Description = description;
        UpdateTime = DateTime.UtcNow;
    }

    public void AddKeyPrefix(string prefix)
    {
        if (!KeyPrefixes.Contains(prefix))
        {
            KeyPrefixes.Add(prefix);
            UpdateTime = DateTime.UtcNow;
        }
    }

    public void RemoveKeyPrefix(string prefix)
    {
        if (KeyPrefixes.Remove(prefix))
        {
            UpdateTime = DateTime.UtcNow;
        }
    }

    public void UpdateKeyPrefixes(List<string> prefixes)
    {
        KeyPrefixes = prefixes;
        UpdateTime = DateTime.UtcNow;
    }
}
