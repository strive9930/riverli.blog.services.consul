using MediatR;
using RiverLi.DDD.Core.Application.Common.Models;
using RiverLi.Blog.Services.Consul.Domain.Interfaces;

namespace RiverLi.Blog.Services.Consul.Application.Features.ConfigGroups.Commands;

public class DeleteConfigGroupHandler : IRequestHandler<DeleteConfigGroupCommand, Result<bool>>
{
    private readonly IConfigGroupRepository _repository;

    public DeleteConfigGroupHandler(IConfigGroupRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<bool>> Handle(DeleteConfigGroupCommand request, CancellationToken cancellationToken)
    {
        var existing = await _repository.GetByNameAsync(request.GroupName, request.Environment, cancellationToken);
        if (existing == null)
            return Result<bool>.FailResult($"配置组 '{request.GroupName}' 不存在");

        var deleted = await _repository.DeleteAsync(request.GroupName, request.Environment, cancellationToken);
        return deleted
            ? Result<bool>.SuccessResult(true, "配置组删除成功")
            : Result<bool>.FailResult("配置组删除失败");
    }
}
