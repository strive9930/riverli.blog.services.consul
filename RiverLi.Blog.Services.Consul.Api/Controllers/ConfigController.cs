using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RiverLi.Blog.Infrastructure.Shared.Controllers;
using RiverLi.Blog.Services.Consul.Application.Common.Dto;
using RiverLi.Blog.Services.Consul.Application.Features.ConfigItems.Commands;
using RiverLi.Blog.Services.Consul.Application.Features.ConfigItems.Queries;

namespace RiverLi.Blog.Services.Consul.Api.Controllers;

[Route("api/consul/config")]
public class ConfigController : BaseApiController
{
    /// <summary>
    /// 按 key 获取配置项
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetByKey([FromQuery] string key, [FromQuery] string env = "dev")
    {
        return await ExecuteQuery(new GetConfigItemByKeyQuery(key, env));
    }

    /// <summary>
    /// 按前缀列出所有配置项
    /// </summary>
    [HttpGet("prefix")]
    [AllowAnonymous]
    public async Task<IActionResult> GetByPrefix([FromQuery] string? prefix, [FromQuery] string env = "dev")
    {
        return await ExecuteQuery(new GetConfigItemsByPrefixQuery(prefix ?? string.Empty, env));
    }

    /// <summary>
    /// 聚合获取服务的所有配置（common + service-specific）
    /// </summary>
    [HttpGet("service/{serviceName}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetAllForService(string serviceName, [FromQuery] string env = "dev")
    {
        return await ExecuteQuery(new GetAllConfigForServiceQuery(serviceName, env));
    }

    /// <summary>
    /// 获取纯值（无元数据），服务启动拉取用
    /// </summary>
    [HttpGet("raw")]
    [AllowAnonymous]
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
