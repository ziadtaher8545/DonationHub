using Microsoft.Extensions.Localization;
using DonationHub.Application.Validators;
using DonationHub.Application;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.DeleteCampaign
{
    public class DeleteCampaignValidator : LocalizedValidator<DeleteCampaignCommand>
    {
        public DeleteCampaignValidator(IStringLocalizer<SharedResource> localizer) : base(localizer)
        {
            RuleFor(ca => ca.Id).NotEmpty().WithMessage(_ => Message("The Id Is Required."));
        }
    }
}
