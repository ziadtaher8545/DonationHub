using DonationHub.Application.Dtos;
using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Categories.UpdateCategory
{
    public record UpdateCategoryCommand(Guid Id, string NameAr, string NameEn, string? DescriptionAr, string? DescriptionEn) : IRequest<Result<CategoryToUpdateDto>>
    {
    }
}
