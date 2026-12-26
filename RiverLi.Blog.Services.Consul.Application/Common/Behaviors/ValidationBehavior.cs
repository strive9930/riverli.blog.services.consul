using FluentValidation;
using MediatR;
using RiverLi.DDD.Core.Application.Common.Models;

namespace RiverLi.Blog.Services.Consul.Application.Common.Behaviors;

/// <summary>
/// MediatR 验证管道（2026-12-27 补齐）：此前只注册了 FluentValidation 校验器、
/// 未挂管道，校验实际不执行。失败时按返回类型构造 Result 失败结果（与 Blog 服务一致）。
/// </summary>
public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
        => _validators = validators;

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (_validators.Any())
        {
            var context = new ValidationContext<TRequest>(request);
            var results = await Task.WhenAll(_validators.Select(v => v.ValidateAsync(context, cancellationToken)));
            var failures = results.SelectMany(r => r.Errors).Where(f => f != null).ToList();
            if (failures.Any())
            {
                var errorMessage = string.Join("; ", failures.Select(f => f.ErrorMessage));
                if (typeof(TResponse).IsGenericType && typeof(TResponse).GetGenericTypeDefinition() == typeof(Result<>))
                {
                    var failMethod = typeof(TResponse).GetMethod("FailResult", new[] { typeof(string) });
                    if (failMethod != null)
                        return (TResponse)failMethod.Invoke(null, new object[] { errorMessage })!;
                }
                if (typeof(TResponse) == typeof(Result))
                    return (TResponse)(object)Result.FailResult(errorMessage);
                throw new ValidationException(failures);
            }
        }
        return await next();
    }
}
