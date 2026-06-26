using MediatR;
using RiverLi.DDD.Core.Application.Common.Models;
using RiverLi.Blog.Services.Consul.Application.Common.Dto;
using RiverLi.Blog.Services.Consul.Domain.Enum;

namespace RiverLi.Blog.Services.Consul.Application.Features.ConfigGroups.Commands;

public record CreateConfigGroupCommand(
    string GroupName,
    string Environment,
    ConfigScope Scope,
    string? ServiceName = null,
    string? Description = null,
    List<string>? KeyPrefixes = null
) : IRequest<Result<ConfigGroupDto>>;
