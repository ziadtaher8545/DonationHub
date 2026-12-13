using Microsoft.Extensions.Localization;
using DonationHub.Application.Validators;
using DonationHub.Application;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Authentication.RefreshToken
{
    public class RefreshTokenValidator : LocalizedValidator<RefreshTokenCommand>
    {
        public RefreshTokenValidator(IStringLocalizer<SharedResource> localizer) : base(localizer)
        {
            RuleFor(rf => rf.RefreshToken).NotEmpty().WithMessage(_ => Message("Refresh Token Mustn't Be Empty "));
        }
    }
}
