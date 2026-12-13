using Microsoft.Extensions.Localization;
using DonationHub.Application.Validators;
using DonationHub.Application;
using DonationHub.Domain.Common.Errors;
using FluentValidation;

namespace DonationHub.Application.Features.Campaigns.CreateCampaign;

public class CreateCamaignCommandValidator : LocalizedValidator<CreateCampaignCommand>
{
    public CreateCamaignCommandValidator(IStringLocalizer<SharedResource> localizer) : base(localizer)
    {
        RuleFor(x => x.TitleEn)
            .NotEmpty()
            .WithMessage(_ => Message("Campaign title in English is required."))
            .MaximumLength(200).WithMessage(_ => Message("Validation.MaximumLength"));

        RuleFor(x => x.TitleAr)
            .NotEmpty()
            .WithMessage(_ => Message("Campaign title in Arabic is required."))
            .MaximumLength(200).WithMessage(_ => Message("Validation.MaximumLength"));

        RuleFor(x => x.DescriptionEn)
            .MaximumLength(2000).WithMessage(_ => Message("Validation.MaximumLength"))
            .When(x => !string.IsNullOrWhiteSpace(x.DescriptionEn));

        RuleFor(x => x.DescriptionAr)
            .MaximumLength(2000).WithMessage(_ => Message("Validation.MaximumLength"))
            .When(x => !string.IsNullOrWhiteSpace(x.DescriptionAr));

        RuleFor(x => x.GoalAmount)
            .NotNull().WithMessage(_ => Message("Validation.Required"))
            .Must(x => x > 0)
      //.WithState();
      .WithMessage(_ => Message("Campaign goal amount must be greater than zero."));

        RuleFor(x => x.EndDate)
            .Must(endDate => endDate > DateTimeOffset.UtcNow)
        //.WithState(_ => CampaignErrors.EndDateInPast);
        .WithMessage(_ => Message("Campaign end date must be in the future."));

        RuleFor(x => x.CategoryId)
            .NotEmpty().WithMessage(_ => Message("Validation.Required"))
        //.WithState(_ => CategoryErrors.NotFound);

        .WithMessage(_ => Message("Category is required."));
    }
}
