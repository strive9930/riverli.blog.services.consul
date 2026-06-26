using MediatR;
using RiverLi.DDD.Core.Application.Common.Models;
using RiverLi.Blog.Services.Consul.Application.Common.Dto;
using RiverLi.Blog.Services.Consul.Domain.Enum;

namespace RiverLi.Blog.Services.Consul.Application.Features.ConfigItems.Commands;

public record UpdateConfigItemCommand(
    string Key,
    string Value,
    string Environment,
    ConfigValueType? ValueType = null,
    string? Description = null
) : IRequest<Result<ConfigItemDto>>;
