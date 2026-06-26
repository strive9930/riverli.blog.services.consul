using MediatR;
using RiverLi.DDD.Core.Application.Common.Models;

namespace RiverLi.Blog.Services.Consul.Application.Features.ConfigGroups.Commands;

public record DeleteConfigGroupCommand(
    string GroupName,
    string Environment
) : IRequest<Result<bool>>;
