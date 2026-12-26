using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RiverLi.Blog.Infrastructure.Shared.Controllers;
using RiverLi.Blog.Services.Consul.Application.Common.Dto;
using RiverLi.Blog.Services.Consul.Application.Features.ConfigItems.Commands;
using RiverLi.Blog.Services.Consul.Application.Features.ConfigItems.Queries;

namespace RiverLi.Blog.Services.Consul.Api.Controllers;

// 配置读接口含敏感配置，全部需登录（JWT），禁止匿名。
// 注意：各服务拉配置走本服务 HTTP 且不带凭据，生产 Consul 未部署、拉取实际关闭，
// 当前改授权对生产零影响；将来启用拉取前必须先给共享库 Provider 加服务凭据，
// 否则服务启动拉取将 401。当前只验登录、不验管理员角色/权限。
[Route("api/consul/config")]
public class ConfigController : BaseApiController
{
    /// <summary>
    /// 按 key 获取配置项
    /// </summary>
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetByKey([FromQuery] string key, [FromQuery] string env = "dev")
    {
        return await ExecuteQuery(new GetConfigItemByKeyQuery(key, env));
    }

    /// <summary>
    /// 按前缀列出所有配置项
    /// </summary>
    [HttpGet("prefix")]
    [Authorize]
    public async Task<IActionResult> GetByPrefix([FromQuery] string? prefix, [FromQuery] string env = "dev")
    {
        return await ExecuteQuery(new GetConfigItemsByPrefixQuery(prefix ?? string.Empty, env));
    }

    /// <summary>
    /// 聚合获取服务的所有配置（common + service-specific）
    /// </summary>
    [HttpGet("service/{serviceName}")]
    [Authorize]
    public async Task<IActionResult> GetAllForService(string serviceName, [FromQuery] string env = "dev")
    {
        return await ExecuteQuery(new GetAllConfigForServiceQuery(serviceName, env));
    }

    /// <summary>
    /// 获取纯值（无元数据），服务启动拉取用
    /// </summary>
    [HttpGet("raw")]
    [Authorize]
    public async Task<IActionResult> GetRawValue([FromQuery] string key, [FromQuery] string env = "dev")
    {
        return await ExecuteQuery(new GetConfigValueRawQuery(key, env));
    }

    /// <summary>
    /// 创建配置项
    /// </summary>
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] CreateConfigItemCommand command)
    {
        return await ExecuteCommand(command);
    }

    /// <summary>
    /// 更新配置项
    /// </summary>
    [HttpPut]
    [Authorize]
    public async Task<IActionResult> Update([FromBody] UpdateConfigItemCommand command)
    {
        return await ExecuteCommand(command);
    }

    /// <summary>
    /// 删除配置项
    /// </summary>
    [HttpDelete]
    [Authorize]
    public async Task<IActionResult> Delete([FromQuery] string key, [FromQuery] string env = "dev")
    {
        return await ExecuteCommand(new DeleteConfigItemCommand(key, env));
    }

    /// <summary>
    /// 批量删除配置项
    /// </summary>
    [HttpPost("batch-delete")]
    [Authorize]
    public async Task<IActionResult> BatchDelete([FromBody] BatchDeleteConfigItemsCommand command)
    {
        return await ExecuteCommand(command);
    }
}
