using MediatR;
using RiverLi.DDD.Core.Application.Common.Models;
using RiverLi.Blog.Services.Consul.Domain.Interfaces;

namespace RiverLi.Blog.Services.Consul.Application.Features.ConfigItems.Commands;

public class BatchDeleteConfigItemsHandler : IRequestHandler<BatchDeleteConfigItemsCommand, Result<bool>>
{
    private readonly IConfigItemRepository _repository;

    public BatchDeleteConfigItemsHandler(IConfigItemRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<bool>> Handle(BatchDeleteConfigItemsCommand request, CancellationToken cancellationToken)
    {
        var failedKeys = new List<string>();

        foreach (var key in request.Keys)
        {
            var fullPath = key.Contains('/') ? key : $"{request.Environment}/common/{key}";
            var deleted = await _repository.DeleteAsync(fullPath, cancellationToken);
            if (!deleted)
                failedKeys.Add(key);
        }

        if (failedKeys.Count > 0)
            return Result<bool>.FailResult($"以下配置项删除失败: {string.Join(", ", failedKeys)}");

        return Result<bool>.SuccessResult(true, $"成功删除 {request.Keys.Count} 个配置项");
    }
}
