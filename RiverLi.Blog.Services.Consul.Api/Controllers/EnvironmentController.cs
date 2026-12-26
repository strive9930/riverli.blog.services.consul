using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RiverLi.Blog.Infrastructure.Shared.Controllers;
using RiverLi.Blog.Services.Consul.Application.Features.Environments.Queries;

namespace RiverLi.Blog.Services.Consul.Api.Controllers;

[Route("api/consul/environment")]
public class EnvironmentController : BaseApiController
{
    /// <summary>
    /// 列出所有环境（需登录，禁止匿名）
    /// </summary>
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetAll()
    {
        return await ExecuteQuery(new GetEnvironmentsQuery());
    }
}
