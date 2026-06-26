using RiverLi.Blog.Services.Consul.Domain.Enum;

namespace RiverLi.Blog.Services.Consul.Application.Common.Dto;

/// <summary>
/// 配置项 DTO
/// </summary>
public record ConfigItemDto
{
    public string Key { get; init; } = string.Empty;
    public string Value { get; init; } = string.Empty;
    public ConfigValueType ValueType { get; init; }
    public string? Description { get; init; }
    public string Environment { get; init; } = "dev";
    public ConfigScope Scope { get; init; }
    public string? ServiceName { get; init; }
    public ulong ModifyIndex { get; init; }
    public DateTime CreateTime { get; init; }
    public DateTime UpdateTime { get; init; }
}

/// <summary>
/// 配置组 DTO
/// </summary>
public record ConfigGroupDto
{
    public string GroupName { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string Environment { get; init; } = "dev";
    public ConfigScope Scope { get; init; }
    public string? ServiceName { get; init; }
    public List<string> KeyPrefixes { get; init; } = [];
    public List<ConfigItemDto> Items { get; init; } = [];
}

/// <summary>
/// 服务聚合配置响应
/// </summary>
public record ServiceConfigResponse
{
    public string ServiceName { get; init; } = string.Empty;
    public string Environment { get; init; } = "dev";
    public Dictionary<string, string> CommonConfig { get; init; } = new();
    public Dictionary<string, string> ServiceConfig { get; init; } = new();
}
