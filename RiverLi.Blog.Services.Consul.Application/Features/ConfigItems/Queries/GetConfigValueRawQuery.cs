using MediatR;
using RiverLi.DDD.Core.Application.Common.Models;

namespace RiverLi.Blog.Services.Consul.Application.Features.ConfigItems.Queries;

public record GetConfigValueRawQuery(
    string Key,
    string Environment
) : IRequest<Result<string>>;
