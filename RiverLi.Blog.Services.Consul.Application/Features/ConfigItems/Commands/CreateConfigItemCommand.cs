using MediatR;
using RiverLi.DDD.Core.Application.Common.Models;
using RiverLi.Blog.Services.Consul.Application.Common.Dto;
using RiverLi.Blog.Services.Consul.Domain.Enum;

namespace RiverLi.Blog.Services.Consul.Application.Features.ConfigItems.Commands;

public record CreateConfigItemCommand(
    string Key,
    string Value,
    ConfigValueType ValueType,
    string Environment,
    ConfigScope Scope,
    string? ServiceName = null,
    string? Description = null
) : IRequest<Result<ConfigItemDto>>;
