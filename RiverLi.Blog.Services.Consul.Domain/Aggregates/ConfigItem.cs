using RiverLi.Blog.Services.Consul.Domain.Enum;

namespace RiverLi.Blog.Services.Consul.Domain.Aggregates;

/// <summary>
/// 配置项聚合根
/// </summary>
public class ConfigItem
{
    public string Key { get; private set; } = string.Empty;
    public string Value { get; private set; } = string.Empty;
    public ConfigValueType ValueType { get; private set; }
    public string? Description { get; private set; }
    public string Environment { get; private set; } = "dev";
    public ConfigScope Scope { get; private set; }
    public string? ServiceName { get; private set; }
    public ulong ModifyIndex { get; private set; }
    public DateTime CreateTime { get; private set; }
    public DateTime UpdateTime { get; private set; }

    private ConfigItem() { }

    public static ConfigItem Create(
        string key,
        string value,
        ConfigValueType valueType,
        string environment,
        ConfigScope scope,
        string? serviceName = null,
        string? description = null)
    {
        return new ConfigItem
        {
            Key = key,
            Value = value,
            ValueType = valueType,
            Environment = environment,
            Scope = scope,
            ServiceName = serviceName,
            Description = description,
            CreateTime = DateTime.UtcNow,
            UpdateTime = DateTime.UtcNow
        };
    }

    public void UpdateValue(string newValue, ConfigValueType? newType = null)
    {
        Value = newValue;
        if (newType.HasValue)
            ValueType = newType.Value;
        UpdateTime = DateTime.UtcNow;
    }

    public void UpdateDescription(string? description)
    {
        Description = description;
        UpdateTime = DateTime.UtcNow;
    }

    public void SetModifyIndex(ulong modifyIndex)
    {
        ModifyIndex = modifyIndex;
    }
}
