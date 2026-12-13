using DonationHub.Application.Common.Caching;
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

namespace DonationHub.Application.Features.Categories.CreateCategory
{
    internal class CreateCategoryHandler : IRequestHandler<CreateCategoryCommand, Result>
    {

        private readonly IGenericRepository<Domain.Entities.Category> _categoryRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<CreateCategoryCommand> _validator;
        private readonly ICacheInvalidationService _cacheInvalidationService;

        public CreateCategoryHandler(IGenericRepository<Category> categoryRepo, IUnitOfWork unitOfWork, IValidator<CreateCategoryCommand> validator, ICacheInvalidationService cacheInvalidationService)
        {
            _categoryRepo = categoryRepo;
            _unitOfWork = unitOfWork;
            _validator = validator;
            _cacheInvalidationService = cacheInvalidationService;
        }

        public async Task<Result> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            //var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            //if (!validationResult.IsValid)
            //{
            //    // return result 
            //    return CategoryErrors.NotFound;
            //}

            var category = Category.Create(new Name(request.NameAr, request.NameEn),
                request.DescriptionAr is null && request.DescriptionEn is null ? null : new Description(request.DescriptionAr ?? string.Empty, request.DescriptionEn ?? string.Empty));


            await _categoryRepo.CreateAsync(category, cancellationToken);

            var resultSave = await _unitOfWork.SaveChangesAsync(cancellationToken);
            if (resultSave.IsFailure) return resultSave.Error!;

            _cacheInvalidationService.InvalidateResource(CacheResources.Categories);
            return Result.Success();





        }
    }
}
