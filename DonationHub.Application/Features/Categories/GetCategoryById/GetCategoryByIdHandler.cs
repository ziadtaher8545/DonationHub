using DonationHub.Application.Dtos;
using DonationHub.Application.Common.Caching;
using DonationHub.Application.Interfaces;
using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using DonationHub.Application.Localization;

namespace DonationHub.Application.Features.Categories.GetCategoryById
{
    internal class GetCategoryByIdHandler : IRequestHandler<GetCategoryByIdQuery, Result<CategoryPublicDto>>
    {
        private readonly IDonationDbContext _context;
        private readonly ICacheService _cacheService;
        private readonly ICacheVersionService _cacheVersionService;
        public GetCategoryByIdHandler(IDonationDbContext context, ICacheService cacheService, ICacheVersionService cacheVersionService)
        {
            _context = context;
            _cacheService = cacheService;
            _cacheVersionService = cacheVersionService;
        }

        private async Task<Result<CategoryPublicDto>> GetDataAsync(GetCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            var category = await _context.Categories.AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);
            if (category == null) return CategoryErrors.NotFound;
            return new CategoryPublicDto(
                category.Id,
                RequestLanguage.Select(category.Name.NameAr, category.Name.NameEn),
                RequestLanguage.Select(category.Description?.DescriptionAr, category.Description?.DescriptionEn));
        }

        public Task<Result<CategoryPublicDto>> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            var version = _cacheVersionService.GetVersion(CacheResources.Categories);
            var cacheKey = CacheKeyBuilder.CategoryDetails(version, request.Id, RequestLanguage.Current);
            return _cacheService.GetOrCreateAsync<CategoryPublicDto>(cacheKey, ct => GetDataAsync(request, ct), cancellationToken);
        }
    }
}
