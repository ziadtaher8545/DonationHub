using Microsoft.Extensions.Localization;
using DonationHub.Application.Validators;
using DonationHub.Application;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Authentication.Login
{
    public class LoginValidator : LocalizedValidator<LoginCommand>
    {
        public LoginValidator(IStringLocalizer<SharedResource> localizer) : base(localizer)
        {
            RuleFor(rg => rg.Email)
            .NotEmpty().WithMessage(_ => Message("Email is Required."))
            .EmailAddress().WithMessage(_ => Message("Invalid Email."));

            RuleFor(rg => rg.Password)
                .NotEmpty().WithMessage(_ => Message("Password is Required."))
                .MinimumLength(8).WithMessage(_ => Message("Password Must be at least 8 characters."))
                .Matches("[A-Z]").WithMessage(_ => Message("Password must contain at least one uppercase letter."))
                .Matches("[a-z]").WithMessage(_ => Message("Password must contain at least one lowercase letter."))
                .Matches("[0-9]").WithMessage(_ => Message("Password must contain at least one number."))
                .Matches("[^a-zA-Z0-9]").WithMessage(_ => Message("Password must contain at least one special character."));
        }


    }
}
