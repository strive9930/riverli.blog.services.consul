namespace RiverLi.Blog.Services.Consul.Infrastructure.Consul;

/// <summary>
/// Consul 连接配置
/// </summary>
public class ConsulOptions
{
    public const string SectionName = "Consul";

    public string Address { get; set; } = "http://localhost:8500";
    public string? Datacenter { get; set; }
    public string? Token { get; set; }
    public string KeyPrefix { get; set; } = "riverli-blog/";
}
