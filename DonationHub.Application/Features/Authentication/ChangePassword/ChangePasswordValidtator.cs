using Microsoft.Extensions.Localization;
using DonationHub.Application.Validators;
using DonationHub.Application;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Authentication.ChangePassword
{



    internal class ChangePasswordCommandValidator
        : LocalizedValidator<ChangePasswordCommand>
    {
        public ChangePasswordCommandValidator(IStringLocalizer<SharedResource> localizer) : base(localizer)
        {
            RuleFor(x => x.CurrentPassword)
                .NotEmpty()
                .WithErrorCode("Auth.CurrentPasswordRequired").WithMessage(_ => Message("Validation.InvalidValue"));

            RuleFor(x => x.NewPassword)
               .NotEmpty().WithMessage(_ => Message("Password is Required."))
                .MinimumLength(8).WithMessage(_ => Message("Password Must be at least 8 characters."))
                .Matches("[A-Z]").WithMessage(_ => Message("Password must contain at least one uppercase letter."))
                .Matches("[a-z]").WithMessage(_ => Message("Password must contain at least one lowercase letter."))
                .Matches("[0-9]").WithMessage(_ => Message("Password must contain at least one number."))
                .Matches("[^a-zA-Z0-9]").WithMessage(_ => Message("Password must contain at least one special character."));

            RuleFor(x => x.ConfirmNewPassword)
                .NotEmpty()
                .WithErrorCode("Auth.ConfirmPasswordRequired").WithMessage(_ => Message("Validation.InvalidValue"))
                .Equal(x => x.NewPassword)
                .WithErrorCode("Auth.PasswordMismatch").WithMessage(_ => Message("Validation.InvalidValue"));
        }
    }

}
