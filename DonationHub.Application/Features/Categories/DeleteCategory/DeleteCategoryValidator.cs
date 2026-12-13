using Microsoft.Extensions.Localization;
using DonationHub.Application.Validators;
using DonationHub.Application;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Categories.DeleteCategory
{
    public class DeleteCategoryValidator : LocalizedValidator<DeleteCategoryCommand>
    {
        public DeleteCategoryValidator(IStringLocalizer<SharedResource> localizer) : base(localizer)
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage(_ => Message("Id is Requierd."));
        }
    }
}
