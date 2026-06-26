using MediatR;
using RiverLi.DDD.Core.Application.Common.Models;
using RiverLi.Blog.Services.Consul.Application.Common.Dto;

namespace RiverLi.Blog.Services.Consul.Application.Features.ConfigGroups.Commands;

public record UpdateConfigGroupCommand(
    string GroupName,
    string Environment,
    string? Description = null,
    List<string>? KeyPrefixes = null
) : IRequest<Result<ConfigGroupDto>>;
