using MediatR;
using RiverLi.DDD.Core.Application.Common.Models;
using RiverLi.Blog.Services.Consul.Application.Common.Interfaces;

namespace RiverLi.Blog.Services.Consul.Application.Features.ConfigItems.Queries;

public class GetConfigValueRawHandler : IRequestHandler<GetConfigValueRawQuery, Result<string>>
{
    private readonly IConsulClientWrapper _consul;

    public GetConfigValueRawHandler(IConsulClientWrapper consul)
    {
        _consul = consul;
    }

    public async Task<Result<string>> Handle(GetConfigValueRawQuery request, CancellationToken cancellationToken)
    {
        var fullPath = request.Key.Contains('/') ? request.Key : $"{request.Environment}/common/{request.Key}";
        var value = await _consul.GetRawValueAsync(fullPath, cancellationToken);

        if (value == null)
            return Result<string>.FailResult($"配置项 '{fullPath}' 不存在");

        return Result<string>.SuccessResult(value);
    }
}
