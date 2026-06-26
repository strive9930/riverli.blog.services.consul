using MediatR;
using RiverLi.DDD.Core.Application.Common.Models;
using RiverLi.Blog.Services.Consul.Domain.Interfaces;

namespace RiverLi.Blog.Services.Consul.Application.Features.ConfigItems.Commands;

public class DeleteConfigItemHandler : IRequestHandler<DeleteConfigItemCommand, Result<bool>>
{
    private readonly IConfigItemRepository _repository;

    public DeleteConfigItemHandler(IConfigItemRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<bool>> Handle(DeleteConfigItemCommand request, CancellationToken cancellationToken)
    {
        var fullPath = request.Key.Contains('/') ? request.Key : $"{request.Environment}/common/{request.Key}";
        var existing = await _repository.GetByKeyAsync(fullPath, cancellationToken);

        if (existing == null)
            return Result<bool>.FailResult($"配置项 '{fullPath}' 不存在");

        var deleted = await _repository.DeleteAsync(fullPath, cancellationToken);
        return deleted
            ? Result<bool>.SuccessResult(true, "配置项删除成功")
            : Result<bool>.FailResult("配置项删除失败");
    }
}
