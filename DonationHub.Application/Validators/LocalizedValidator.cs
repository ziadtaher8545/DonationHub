using FluentValidation;
using Microsoft.Extensions.Localization;

namespace DonationHub.Application.Validators;

public abstract class LocalizedValidator<T> : AbstractValidator<T> where T : notnull
{
    private readonly IStringLocalizer<SharedResource> _localizer;

    protected LocalizedValidator(IStringLocalizer<SharedResource> localizer) => _localizer = localizer;

    protected string Message(string key) => _localizer[key].Value;
}

