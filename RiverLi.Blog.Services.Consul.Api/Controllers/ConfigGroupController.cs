using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RiverLi.Blog.Infrastructure.Shared.Controllers;
using RiverLi.Blog.Services.Consul.Application.Features.ConfigGroups.Commands;
using RiverLi.Blog.Services.Consul.Application.Features.ConfigGroups.Queries;

namespace RiverLi.Blog.Services.Consul.Api.Controllers;

// 配置组读接口含配置项详情，全部需登录（JWT），禁止匿名；只验登录、不验管理员角色/权限。
[Route("api/consul/configgroup")]
public class ConfigGroupController : BaseApiController
{
    /// <summary>
    /// 列出所有配置组
    /// </summary>
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetAll([FromQuery] string env = "dev")
    {
        return await ExecuteQuery(new GetConfigGroupsQuery(env));
    }

    /// <summary>
    /// 获取配置组详情（含包含的配置项）
    /// </summary>
    [HttpGet("{groupName}")]
    [Authorize]
    public async Task<IActionResult> GetDetail(string groupName, [FromQuery] string env = "dev")
    {
        return await ExecuteQuery(new GetConfigGroupDetailQuery(groupName, env));
    }

    /// <summary>
    /// 创建配置组
    /// </summary>
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] CreateConfigGroupCommand command)
    {
        return await ExecuteCommand(command);
    }

    /// <summary>
    /// 更新配置组
    /// </summary>
    [HttpPut("{groupName}")]
    [Authorize]
    public async Task<IActionResult> Update(string groupName, [FromBody] UpdateConfigGroupCommand command)
    {
        if (groupName != command.GroupName)
            return Fail("路径中的组名与请求体不一致");

        return await ExecuteCommand(command);
    }

    /// <summary>
    /// 删除配置组
    /// </summary>
    [HttpDelete("{groupName}")]
    [Authorize]
    public async Task<IActionResult> Delete(string groupName, [FromQuery] string env = "dev")
    {
        return await ExecuteCommand(new DeleteConfigGroupCommand(groupName, env));
    }
}
