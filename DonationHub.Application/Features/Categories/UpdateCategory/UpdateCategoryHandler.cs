using DonationHub.Application.Common.Caching;
using DonationHub.Application.Dtos;
using DonationHub.Application.Interfaces;
using DonationHub.Application.Interfaces.Rpositories;
using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Entities;
using DonationHub.Domain.ValueObjects;
using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Categories.UpdateCategory
{
    internal class UpdateCategoryHandler : IRequestHandler<UpdateCategoryCommand, Result<CategoryToUpdateDto>>
    {
        private readonly IValidator<UpdateCategoryCommand> _validator;
        private readonly IGenericRepository<Category> _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICacheInvalidationService _cacheInvalidationService;

        public UpdateCategoryHandler(IValidator<UpdateCategoryCommand> validator, IGenericRepository<Category> categoryRepository, IUnitOfWork unitOfWork, ICacheInvalidationService cacheInvalidationService)
        {
            _validator = validator;
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
            _cacheInvalidationService = cacheInvalidationService;
        }

        public async Task<Result<CategoryToUpdateDto>> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
        {
            //var validationResult = await _validator.ValidateAsync(request);
            //if (!validationResult.IsValid)
            //{
            //    // shoud return result
            //    throw new ValidationException(validationResult.Errors);
            //}
            var category = Category.Create(request.Id, new Name(request.NameAr, request.NameEn),
                request.DescriptionAr is null && request.DescriptionEn is null ? null : new Description(request.DescriptionAr ?? string.Empty, request.DescriptionEn ?? string.Empty));
            var resultUpdate = await _categoryRepository.UpdateAsync(category);
            if (!resultUpdate.IsSuccess)
                return resultUpdate.Error!;

            var result = await _unitOfWork.SaveChangesAsync(cancellationToken);
            if (result.IsFailure)
                return result.Error!;

            _cacheInvalidationService.InvalidateResource(CacheResources.Categories);
            _cacheInvalidationService.InvalidateResource(CacheResources.CampaignLists);
            _cacheInvalidationService.InvalidateResource(CacheResources.CampaignDetails);

            return new CategoryToUpdateDto()
            {
                NameAr = category.Name.NameAr,
                NameEn = category.Name.NameEn,
                DescriptionAr = category.Description?.DescriptionAr,
                DescriptionEn = category.Description?.DescriptionEn,

            };




        }
    }
}
