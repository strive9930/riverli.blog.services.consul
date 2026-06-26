using MediatR;
using RiverLi.DDD.Core.Application.Common.Models;
using RiverLi.Blog.Services.Consul.Application.Common.Dto;
using RiverLi.Blog.Services.Consul.Domain.Interfaces;
using RiverLi.Blog.Services.Consul.Domain.ValueObjects;

namespace RiverLi.Blog.Services.Consul.Application.Features.ConfigItems.Commands;

public class UpdateConfigItemHandler : IRequestHandler<UpdateConfigItemCommand, Result<ConfigItemDto>>
{
    private readonly IConfigItemRepository _repository;

    public UpdateConfigItemHandler(IConfigItemRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<ConfigItemDto>> Handle(UpdateConfigItemCommand request, CancellationToken cancellationToken)
    {
        var configKey = new ConfigKey
        {
            Environment = request.Environment,
            Scope = Domain.Enum.ConfigScope.Common, // 会在下面从现有项获取
            KeyName = request.Key
        };

        // 先尝试按完整路径查找
        var fullPath = request.Key.Contains('/') ? request.Key : configKey.FullPath;
        var existing = await _repository.GetByKeyAsync(fullPath, cancellationToken);

        if (existing == null)
            return Result<ConfigItemDto>.FailResult($"配置项 '{fullPath}' 不存在");

        existing.UpdateValue(request.Value, request.ValueType);
        if (request.Description != null)
            existing.UpdateDescription(request.Description);

        var saved = await _repository.UpsertAsync(existing, cancellationToken);

        return Result<ConfigItemDto>.SuccessResult(MapToDto(saved), "配置项更新成功");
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
