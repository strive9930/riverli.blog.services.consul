using MediatR;
using RiverLi.DDD.Core.Application.Common.Models;
using RiverLi.Blog.Services.Consul.Application.Common.Dto;

namespace RiverLi.Blog.Services.Consul.Application.Features.ConfigItems.Queries;

public record GetConfigItemsByPrefixQuery(
    string Prefix,
    string Environment
) : IRequest<Result<List<ConfigItemDto>>>;
