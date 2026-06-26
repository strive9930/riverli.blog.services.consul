using MediatR;
using RiverLi.DDD.Core.Application.Common.Models;
using RiverLi.Blog.Services.Consul.Application.Common.Dto;
using RiverLi.Blog.Services.Consul.Domain.Interfaces;

namespace RiverLi.Blog.Services.Consul.Application.Features.ConfigGroups.Queries;

public class GetConfigGroupsHandler : IRequestHandler<GetConfigGroupsQuery, Result<List<ConfigGroupDto>>>
{
    private readonly IConfigGroupRepository _repository;

    public GetConfigGroupsHandler(IConfigGroupRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<List<ConfigGroupDto>>> Handle(GetConfigGroupsQuery request, CancellationToken cancellationToken)
    {
        var groups = await _repository.GetAllAsync(request.Environment, cancellationToken);

        var dtos = groups.Select(g => new ConfigGroupDto
        {
            GroupName = g.GroupName,
            Description = g.Description,
            Environment = g.Environment,
            Scope = g.Scope,
            ServiceName = g.ServiceName,
            KeyPrefixes = g.KeyPrefixes
        }).ToList();

        return Result<List<ConfigGroupDto>>.SuccessResult(dtos);
    }
}
