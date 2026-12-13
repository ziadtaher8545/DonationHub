using Microsoft.Extensions.Localization;
using DonationHub.Application.Validators;
using DonationHub.Application;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Authentication.UpdateProfile
{
    public class UpdateProfileValidator : LocalizedValidator<UpdateProfileCommand>
    {
        public UpdateProfileValidator(IStringLocalizer<SharedResource> localizer) : base(localizer)
        {


            RuleFor(x => x.FullName)
                .NotEmpty()
                .WithErrorCode("User.FullNameRequired").WithMessage(_ => Message("Validation.InvalidValue"))
                .MaximumLength(100).WithMessage(_ => Message("Validation.MaximumLength"))
                .WithErrorCode("User.FullNameTooLong").WithMessage(_ => Message("Validation.InvalidValue"));

            RuleFor(x => x.PreferredLanguage)
                .NotEmpty()
                .WithErrorCode("User.PreferredLanguageRequired").WithMessage(_ => Message("Validation.InvalidValue"))
                .Must(language =>
                    language == "en" || language == "ar")
                .WithErrorCode("User.InvalidLanguage").WithMessage(_ => Message("Validation.InvalidValue"));
        }
    }
}
