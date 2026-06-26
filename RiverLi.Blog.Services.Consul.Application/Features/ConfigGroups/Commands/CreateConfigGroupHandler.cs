using MediatR;
using RiverLi.DDD.Core.Application.Common.Models;
using RiverLi.Blog.Services.Consul.Application.Common.Dto;
using RiverLi.Blog.Services.Consul.Domain.Aggregates;
using RiverLi.Blog.Services.Consul.Domain.Interfaces;

namespace RiverLi.Blog.Services.Consul.Application.Features.ConfigGroups.Commands;

public class CreateConfigGroupHandler : IRequestHandler<CreateConfigGroupCommand, Result<ConfigGroupDto>>
{
    private readonly IConfigGroupRepository _repository;

    public CreateConfigGroupHandler(IConfigGroupRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<ConfigGroupDto>> Handle(CreateConfigGroupCommand request, CancellationToken cancellationToken)
    {
        var existing = await _repository.GetByNameAsync(request.GroupName, request.Environment, cancellationToken);
        if (existing != null)
            return Result<ConfigGroupDto>.FailResult($"配置组 '{request.GroupName}' 在 {request.Environment} 环境已存在");

        var group = ConfigGroup.Create(
            request.GroupName,
            request.Environment,
            request.Scope,
            request.ServiceName,
            request.Description,
            request.KeyPrefixes);

        var saved = await _repository.SaveAsync(group, cancellationToken);

        return Result<ConfigGroupDto>.SuccessResult(MapToDto(saved), "配置组创建成功");
    }

    private static ConfigGroupDto MapToDto(ConfigGroup group) => new()
    {
        GroupName = group.GroupName,
        Description = group.Description,
        Environment = group.Environment,
        Scope = group.Scope,
        ServiceName = group.ServiceName,
        KeyPrefixes = group.KeyPrefixes
    };
}
