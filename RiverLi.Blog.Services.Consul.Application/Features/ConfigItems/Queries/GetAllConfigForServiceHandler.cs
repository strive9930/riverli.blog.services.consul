using MediatR;
using RiverLi.DDD.Core.Application.Common.Models;
using RiverLi.Blog.Services.Consul.Application.Common.Dto;
using RiverLi.Blog.Services.Consul.Domain.Interfaces;

namespace RiverLi.Blog.Services.Consul.Application.Features.ConfigItems.Queries;

public class GetAllConfigForServiceHandler : IRequestHandler<GetAllConfigForServiceQuery, Result<ServiceConfigResponse>>
{
    private readonly IConfigItemRepository _repository;

    public GetAllConfigForServiceHandler(IConfigItemRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<ServiceConfigResponse>> Handle(GetAllConfigForServiceQuery request, CancellationToken cancellationToken)
    {
        var commonPrefix = $"{request.Environment}/common/";
        var servicePrefix = $"{request.Environment}/service/{request.ServiceName}/";

        var commonItems = await _repository.GetByPrefixAsync(commonPrefix, cancellationToken);
        var serviceItems = await _repository.GetByPrefixAsync(servicePrefix, cancellationToken);

        var commonConfig = commonItems.ToDictionary(
            i => i.Key.Replace(commonPrefix, ""),
            i => i.Value);

        var serviceConfig = serviceItems.ToDictionary(
            i => i.Key.Replace(servicePrefix, ""),
            i => i.Value);

        var response = new ServiceConfigResponse
        {
            ServiceName = request.ServiceName,
            Environment = request.Environment,
            CommonConfig = commonConfig,
            ServiceConfig = serviceConfig
        };

        return Result<ServiceConfigResponse>.SuccessResult(response);
    }
}
