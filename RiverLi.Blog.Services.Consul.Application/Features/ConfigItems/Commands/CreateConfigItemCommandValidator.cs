using FluentValidation;

namespace RiverLi.Blog.Services.Consul.Application.Features.ConfigItems.Commands;

public class CreateConfigItemCommandValidator : AbstractValidator<CreateConfigItemCommand>
{
    public CreateConfigItemCommandValidator()
    {
        RuleFor(x => x.Key)
            .NotEmpty().WithMessage("配置键不能为空")
            .MaximumLength(256).WithMessage("配置键长度不能超过256个字符");

        RuleFor(x => x.Value)
            .NotNull().WithMessage("配置值不能为空");

        RuleFor(x => x.Environment)
            .NotEmpty().WithMessage("环境不能为空")
            .Must(e => e is "dev" or "staging" or "prod")
            .WithMessage("环境必须是 dev、staging 或 prod");

        RuleFor(x => x.ServiceName)
            .NotEmpty().WithMessage("服务名称不能为空")
            .When(x => x.Scope == Domain.Enum.ConfigScope.ServiceSpecific);

    }
}
