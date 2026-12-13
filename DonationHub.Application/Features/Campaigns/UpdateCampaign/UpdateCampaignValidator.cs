using Microsoft.Extensions.Localization;
using DonationHub.Application.Validators;
using DonationHub.Application;
using DonationHub.Application.Features.Campaigns.CreateCampaign;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.UpdateCampaign
{


    public class UpdateCampaignValidator : LocalizedValidator<UpdateCampaignCommand>
    {
        public UpdateCampaignValidator(TimeProvider timeProvider, IStringLocalizer<SharedResource> localizer) : base(localizer)
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage(_ => Message("Validation.Required"));

            RuleFor(x => x.TitleEn)
                .NotEmpty().WithMessage(_ => Message("Validation.Required"))
                .MaximumLength(200)
                .WithMessage(_ => Message("Title (En) Must Be At Most 200 chars."))
           ;

            RuleFor(x => x.TitleAr)
                .NotEmpty().WithMessage(_ => Message("Validation.Required"))
                .MaximumLength(200)
                .WithMessage(_ => Message("Title (Ar) Must Be At Most 200 chars."));


            RuleFor(x => x.DescriptionEn)
                .Empty().WithMessage(_ => Message("Validation.MustBeEmpty"))
                .MaximumLength(2000)
                .WithMessage(_ => Message("Description (En) Must Be At Most 2000 chars."));

            RuleFor(x => x.DescriptionAr)
                .Empty().WithMessage(_ => Message("Validation.MustBeEmpty"))
                .MaximumLength(2000)
                .WithMessage(_ => Message("Description (Ar) Must Be At Most 2000 chars."));


            RuleFor(x => x.GoalAmount)
                .GreaterThan(0).WithMessage(_ => Message("GoalAmount Must Be Greater Than 0."));


            RuleFor(x => x.EndDate)
                .Must(endDate => endDate > timeProvider.GetUtcNow())
                .WithMessage(_ => Message("Campaign end date must be in the future."));

            RuleFor(x => x.RowVersion)
                .NotEmpty().WithMessage(_ => Message("Validation.Required"))
                .Must(BeValidRowVersion)
                .WithMessage(_ => Message("Invalid RowVersion format."));
        }

        private static bool BeValidRowVersion(string rowVersion)
        {
            try
            {
                return Convert.FromBase64String(rowVersion).Length == 8;
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }

}
