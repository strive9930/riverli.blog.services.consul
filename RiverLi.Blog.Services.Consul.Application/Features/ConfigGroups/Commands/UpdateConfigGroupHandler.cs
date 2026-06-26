using MediatR;
using RiverLi.DDD.Core.Application.Common.Models;
using RiverLi.Blog.Services.Consul.Application.Common.Dto;
using RiverLi.Blog.Services.Consul.Domain.Interfaces;

namespace RiverLi.Blog.Services.Consul.Application.Features.ConfigGroups.Commands;

public class UpdateConfigGroupHandler : IRequestHandler<UpdateConfigGroupCommand, Result<ConfigGroupDto>>
{
    private readonly IConfigGroupRepository _repository;

    public UpdateConfigGroupHandler(IConfigGroupRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<ConfigGroupDto>> Handle(UpdateConfigGroupCommand request, CancellationToken cancellationToken)
    {
        var existing = await _repository.GetByNameAsync(request.GroupName, request.Environment, cancellationToken);
        if (existing == null)
            return Result<ConfigGroupDto>.FailResult($"配置组 '{request.GroupName}' 不存在");

        if (request.Description != null)
            existing.UpdateDescription(request.Description);

        if (request.KeyPrefixes != null)
            existing.UpdateKeyPrefixes(request.KeyPrefixes);

        var saved = await _repository.SaveAsync(existing, cancellationToken);

        return Result<ConfigGroupDto>.SuccessResult(MapToDto(saved), "配置组更新成功");
    }

    private static ConfigGroupDto MapToDto(Domain.Aggregates.ConfigGroup group) => new()
    {
        GroupName = group.GroupName,
        Description = group.Description,
        Environment = group.Environment,
        Scope = group.Scope,
        ServiceName = group.ServiceName,
        KeyPrefixes = group.KeyPrefixes
    };
}
