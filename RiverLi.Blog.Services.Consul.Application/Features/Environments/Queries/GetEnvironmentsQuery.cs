using MediatR;
using RiverLi.DDD.Core.Application.Common.Models;

namespace RiverLi.Blog.Services.Consul.Application.Features.Environments.Queries;

public record GetEnvironmentsQuery : IRequest<Result<List<string>>>;
