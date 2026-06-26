using MediatR;
using RiverLi.DDD.Core.Application.Common.Models;
using RiverLi.Blog.Services.Consul.Application.Common.Dto;

namespace RiverLi.Blog.Services.Consul.Application.Features.ConfigGroups.Queries;

public record GetConfigGroupDetailQuery(
    string GroupName,
    string Environment
) : IRequest<Result<ConfigGroupDto>>;
