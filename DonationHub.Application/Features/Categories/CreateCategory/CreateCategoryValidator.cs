using Microsoft.Extensions.Localization;
using DonationHub.Application.Validators;
using DonationHub.Application;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Categories.CreateCategory
{
    public class CreateCategoryValidator : LocalizedValidator<CreateCategoryCommand>
    {
        public CreateCategoryValidator(IStringLocalizer<SharedResource> localizer) : base(localizer)
        {
            RuleFor(cc => cc.NameAr)
                .NotEmpty().WithMessage(_ => Message("NameAr is required."))
                .MaximumLength(100).WithMessage(_ => Message("NameAr must not exceed 100 characters."));
            RuleFor(cc => cc.NameEn)
              .NotEmpty().WithMessage(_ => Message("NameEn is required."))
              .MaximumLength(100).WithMessage(_ => Message("NameEn must not exceed 100 characters."));

            RuleFor(cc => cc.DescriptionAr)
              .MaximumLength(250).WithMessage(_ => Message("DescriptionAr must not exceed 250 characters."))
              .When(cc => !string.IsNullOrWhiteSpace(cc.DescriptionAr));
            RuleFor(cc => cc.DescriptionEn)
              .MaximumLength(250).WithMessage(_ => Message("DescriptionEn must not exceed 250 characters."))
              .When(cc => !string.IsNullOrWhiteSpace(cc.DescriptionEn));

        }
    }
}
