using RiverLi.Blog.Services.Consul.Domain.Enum;

namespace RiverLi.Blog.Services.Consul.Domain.ValueObjects;

/// <summary>
/// 配置键值对象，封装 {env}/{scope}/{serviceName?}/{keyName} 路径解析
/// </summary>
public record ConfigKey
{
    public string Environment { get; init; } = "dev";
    public ConfigScope Scope { get; init; }
    public string? ServiceName { get; init; }
    public string KeyName { get; init; } = string.Empty;

    /// <summary>
    /// 完整路径
    /// </summary>
    public string FullPath => Scope == ConfigScope.Common
        ? $"{Environment}/common/{KeyName}"
        : $"{Environment}/service/{ServiceName}/{KeyName}";

    /// <summary>
    /// 从完整路径解析
    /// </summary>
    public static ConfigKey Parse(string fullPath)
    {
        var parts = fullPath.Split('/', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length < 3)
            throw new ArgumentException($"无效的配置键路径: {fullPath}，格式应为 {{env}}/common/{{key}} 或 {{env}}/service/{{serviceName}}/{{key}}");

        var env = parts[0];
        var scopeStr = parts[1];

        if (scopeStr == "common")
        {
            return new ConfigKey
            {
                Environment = env,
                Scope = ConfigScope.Common,
                ServiceName = null,
                KeyName = string.Join("/", parts.Skip(2))
            };
        }

        if (scopeStr == "service" && parts.Length >= 4)
        {
            return new ConfigKey
            {
                Environment = env,
                Scope = ConfigScope.ServiceSpecific,
                ServiceName = parts[2],
                KeyName = string.Join("/", parts.Skip(3))
            };
        }

        throw new ArgumentException($"无法解析配置键路径: {fullPath}");
    }

    /// <summary>
    /// 尝试从完整路径解析
    /// </summary>
    public static bool TryParse(string fullPath, out ConfigKey? key)
    {
        try
        {
            key = Parse(fullPath);
            return true;
        }
        catch
        {
            key = null;
            return false;
        }
    }
}
