using MediatR;
using RiverLi.DDD.Core.Application.Common.Models;
using RiverLi.Blog.Services.Consul.Application.Common.Dto;
using RiverLi.Blog.Services.Consul.Domain.Aggregates;
using RiverLi.Blog.Services.Consul.Domain.Interfaces;
using RiverLi.Blog.Services.Consul.Domain.ValueObjects;

namespace RiverLi.Blog.Services.Consul.Application.Features.ConfigItems.Commands;

public class CreateConfigItemHandler : IRequestHandler<CreateConfigItemCommand, Result<ConfigItemDto>>
{
    private readonly IConfigItemRepository _repository;

    public CreateConfigItemHandler(IConfigItemRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<ConfigItemDto>> Handle(CreateConfigItemCommand request, CancellationToken cancellationToken)
    {
        var configKey = new ConfigKey
        {
            Environment = request.Environment,
            Scope = request.Scope,
            ServiceName = request.ServiceName,
            KeyName = request.Key
        };

        var existing = await _repository.GetByKeyAsync(configKey.FullPath, cancellationToken);
        if (existing != null)
            return Result<ConfigItemDto>.FailResult($"配置项 '{configKey.FullPath}' 已存在");

        var item = ConfigItem.Create(
            configKey.FullPath,
            request.Value,
            request.ValueType,
            request.Environment,
            request.Scope,
            request.ServiceName,
            request.Description);

        var saved = await _repository.UpsertAsync(item, cancellationToken);

        return Result<ConfigItemDto>.SuccessResult(MapToDto(saved), "配置项创建成功");
    }

    private static ConfigItemDto MapToDto(ConfigItem item) => new()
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
