using MediatR;
using RiverLi.DDD.Core.Application.Common.Models;
using RiverLi.Blog.Services.Consul.Application.Common.Dto;
using RiverLi.Blog.Services.Consul.Domain.Interfaces;

namespace RiverLi.Blog.Services.Consul.Application.Features.ConfigItems.Queries;

public class GetConfigItemsByPrefixHandler : IRequestHandler<GetConfigItemsByPrefixQuery, Result<List<ConfigItemDto>>>
{
    private readonly IConfigItemRepository _repository;

    public GetConfigItemsByPrefixHandler(IConfigItemRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<List<ConfigItemDto>>> Handle(GetConfigItemsByPrefixQuery request, CancellationToken cancellationToken)
    {
        var prefix = string.IsNullOrWhiteSpace(request.Prefix)
            ? request.Environment
            : request.Prefix.Contains('/') ? request.Prefix : $"{request.Environment}/{request.Prefix}";
        var items = await _repository.GetByPrefixAsync(prefix, cancellationToken);

        var dtos = items.Select(item => new ConfigItemDto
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
        }).ToList();

        return Result<List<ConfigItemDto>>.SuccessResult(dtos);
    }
}
