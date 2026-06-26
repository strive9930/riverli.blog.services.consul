using MediatR;
using RiverLi.DDD.Core.Application.Common.Models;
using RiverLi.Blog.Services.Consul.Application.Common.Interfaces;

namespace RiverLi.Blog.Services.Consul.Application.Features.Environments.Queries;

public class GetEnvironmentsHandler : IRequestHandler<GetEnvironmentsQuery, Result<List<string>>>
{
    private readonly IConsulClientWrapper _consul;

    private static readonly HashSet<string> KnownEnvironments = ["dev", "staging", "prod"];

    public GetEnvironmentsHandler(IConsulClientWrapper consul)
    {
        _consul = consul;
    }

    public async Task<Result<List<string>>> Handle(GetEnvironmentsQuery request, CancellationToken cancellationToken)
    {
        var keys = await _consul.GetKeysByPrefixAsync("", cancellationToken);

        var environments = keys
            .Select(k => k.Split('/', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault())
            .Where(e => !string.IsNullOrEmpty(e))
            .Distinct()
            .Where(e => !e!.StartsWith("_")) // 排除 _meta 等内部前缀
            .Cast<string>()
            .OrderBy(e => e)
            .ToList();

        // 如果没有数据，返回默认环境列表
        if (environments.Count == 0)
            environments = KnownEnvironments.ToList();

        return Result<List<string>>.SuccessResult(environments);
    }
}
