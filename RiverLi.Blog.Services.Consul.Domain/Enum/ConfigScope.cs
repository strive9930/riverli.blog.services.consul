namespace RiverLi.Blog.Services.Consul.Domain.Enum;

/// <summary>
/// 配置作用域
/// </summary>
public enum ConfigScope
{
    /// <summary>
    /// 公共配置（所有服务共享）
    /// </summary>
    Common = 0,

    /// <summary>
    /// 服务专属配置
    /// </summary>
    ServiceSpecific = 1
}
