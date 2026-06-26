using MediatR;
using RiverLi.DDD.Core.Application.Common.Models;
using RiverLi.Blog.Services.Consul.Application.Common.Dto;
using RiverLi.Blog.Services.Consul.Domain.Interfaces;

namespace RiverLi.Blog.Services.Consul.Application.Features.ConfigGroups.Queries;

public class GetConfigGroupDetailHandler : IRequestHandler<GetConfigGroupDetailQuery, Result<ConfigGroupDto>>
{
    private readonly IConfigGroupRepository _groupRepository;
    private readonly IConfigItemRepository _itemRepository;

    public GetConfigGroupDetailHandler(IConfigGroupRepository groupRepository, IConfigItemRepository itemRepository)
    {
        _groupRepository = groupRepository;
        _itemRepository = itemRepository;
    }

    public async Task<Result<ConfigGroupDto>> Handle(GetConfigGroupDetailQuery request, CancellationToken cancellationToken)
    {
        var group = await _groupRepository.GetByNameAsync(request.GroupName, request.Environment, cancellationToken);
        if (group == null)
            return Result<ConfigGroupDto>.FailResult($"配置组 '{request.GroupName}' 不存在");

        var items = new List<ConfigItemDto>();
        foreach (var prefix in group.KeyPrefixes)
        {
            var prefixItems = await _itemRepository.GetByPrefixAsync(prefix, cancellationToken);
            items.AddRange(prefixItems.Select(item => new ConfigItemDto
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
            }));
        }

        return Result<ConfigGroupDto>.SuccessResult(new ConfigGroupDto
        {
            GroupName = group.GroupName,
            Description = group.Description,
            Environment = group.Environment,
            Scope = group.Scope,
            ServiceName = group.ServiceName,
            KeyPrefixes = group.KeyPrefixes,
            Items = items
        });
    }
}
