using MediatR;
using RiverLi.DDD.Core.Application.Common.Models;
using RiverLi.Blog.Services.Consul.Application.Common.Dto;
using RiverLi.Blog.Services.Consul.Domain.Interfaces;

namespace RiverLi.Blog.Services.Consul.Application.Features.ConfigItems.Queries;

public class GetConfigItemByKeyHandler : IRequestHandler<GetConfigItemByKeyQuery, Result<ConfigItemDto>>
{
    private readonly IConfigItemRepository _repository;

    public GetConfigItemByKeyHandler(IConfigItemRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<ConfigItemDto>> Handle(GetConfigItemByKeyQuery request, CancellationToken cancellationToken)
    {
        var fullPath = request.Key.Contains('/') ? request.Key : $"{request.Environment}/common/{request.Key}";
        var item = await _repository.GetByKeyAsync(fullPath, cancellationToken);

        if (item == null)
            return Result<ConfigItemDto>.FailResult($"配置项 '{fullPath}' 不存在");

        return Result<ConfigItemDto>.SuccessResult(MapToDto(item));
    }

    private static ConfigItemDto MapToDto(Domain.Aggregates.ConfigItem item) => new()
    {
        Key = item.Key,
        Value = item.Value,
        ValueType = item.ValueType,
        Description = item.Description,
        Environment = item.Environment,
        Scope = item.Scope,
        ServiceName = item.ServiceName,
        ModifyIndex = item.ModifyIndex,
        CreateTime = item.CreateTime,
        UpdateTime = item.UpdateTime
    };
}
