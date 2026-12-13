using Microsoft.Extensions.Localization;
using DonationHub.Application.Validators;
using DonationHub.Application;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Admin.CreateStaff
{
    public class CreateStaffValidator : LocalizedValidator<CreateStaffCommand>
    {
        public CreateStaffValidator(IStringLocalizer<SharedResource> localizer) : base(localizer)
        {
            RuleFor(cs => cs.Email)
           .NotEmpty().WithMessage(_ => Message("Email is Required."))
           .EmailAddress().WithMessage(_ => Message("Invalid Email."));

            RuleFor(cs => cs.Role)
                .NotEmpty().WithMessage(_ => Message("Role is Required."))
                .Must(r => r is "Admin" or "CampaignManager")
                .WithMessage(_ => Message("Validation.InvalidValue"));
            RuleFor(rg => rg.FullName)
                .NotEmpty().WithMessage(_ => Message("Full Name is Required."))
                .MaximumLength(50).WithMessage(_ => Message("Full name cannot exceed 50 characters."));

            RuleFor(rg => rg.Password)
                .NotEmpty().WithMessage(_ => Message("Password is Required."))
                .MinimumLength(8).WithMessage(_ => Message("Password Must be at least 8 characters."))
                .Matches("[A-Z]").WithMessage(_ => Message("Password must contain at least one uppercase letter."))
                .Matches("[a-z]").WithMessage(_ => Message("Password must contain at least one lowercase letter."))
                .Matches("[0-9]").WithMessage(_ => Message("Password must contain at least one number."))
                .Matches("[^a-zA-Z0-9]").WithMessage(_ => Message("Password must contain at least one special character."));

            RuleFor(rg => rg.PreferredLanguage)
                 .NotEmpty().WithMessage(_ => Message("Validation.Required"))
                .Must(language => language is "en" or "ar")
                .WithMessage(_ => Message("Preferred language must be either 'en' or 'ar'."));




        }
    }
}


