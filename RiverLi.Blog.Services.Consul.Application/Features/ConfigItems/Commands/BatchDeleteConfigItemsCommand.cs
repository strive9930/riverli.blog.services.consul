using MediatR;
using RiverLi.DDD.Core.Application.Common.Models;

namespace RiverLi.Blog.Services.Consul.Application.Features.ConfigItems.Commands;

public record BatchDeleteConfigItemsCommand(
    List<string> Keys,
    string Environment
) : IRequest<Result<bool>>;
