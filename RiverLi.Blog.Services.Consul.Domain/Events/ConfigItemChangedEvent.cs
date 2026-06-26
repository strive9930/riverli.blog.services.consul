namespace RiverLi.Blog.Services.Consul.Domain.Events;

/// <summary>
/// 配置项变更事件（用于未来的变更通知）
/// </summary>
public record ConfigItemChangedEvent(
    string Key,
    string OldValue,
    string NewValue,
    string Environment,
    DateTime ChangedAt);
