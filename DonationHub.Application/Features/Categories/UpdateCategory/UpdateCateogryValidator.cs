using Microsoft.Extensions.Localization;
using DonationHub.Application.Validators;
using DonationHub.Application;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Categories.UpdateCategory
{
    public class UpdateCateogryValidator : LocalizedValidator<UpdateCategoryCommand>
    {
        public UpdateCateogryValidator(IStringLocalizer<SharedResource> localizer) : base(localizer)
        {
            RuleFor(x => x.NameAr)
                .NotEmpty().WithMessage(_ => Message("Name (Arabic) is required."))
                .MaximumLength(100).WithMessage(_ => Message("Name (Arabic) must not exceed 100 characters."));
            RuleFor(x => x.NameEn)
                .NotEmpty().WithMessage(_ => Message("Name (English) is required."))
                .MaximumLength(100).WithMessage(_ => Message("Name (English) must not exceed 100 characters."));
            RuleFor(x => x.DescriptionAr)
                 .MaximumLength(500).WithMessage(_ => Message("Validation.MaximumLength"))
                 .When(x => !string.IsNullOrWhiteSpace(x.DescriptionAr));

            RuleFor(x => x.DescriptionEn)
                .MaximumLength(500).WithMessage(_ => Message("Validation.MaximumLength"))
                .When(x => !string.IsNullOrWhiteSpace(x.DescriptionEn));

        }
    }
}
