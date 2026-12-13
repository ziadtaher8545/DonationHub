using DonationHub.Application.Common.Caching;
using DonationHub.Application.Dtos;
using DonationHub.Application.Interfaces;
using DonationHub.Application.Localization;
using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Application.Features.Categories.GetAllCategories
{
    internal class GetAllCategoriesHandler : IRequestHandler<GetAllCategoriesQuery, Result<List<CategoryPublicDto>>>
    {

        private readonly IDonationDbContext _context;
        private readonly ICacheService _cacheService;
        private readonly ICacheVersionService _cacheVersionService;

        public GetAllCategoriesHandler(IDonationDbContext context, ICacheService cacheService, ICacheVersionService cacheVersionService)
        {

            _context = context;
            _cacheService = cacheService;
            _cacheVersionService = cacheVersionService;
        }

        public async Task<Result<List<CategoryPublicDto>>> GetDataAsync(GetAllCategoriesQuery request, CancellationToken cancellationToken)
        {
            var categories = await _context.Categories.AsNoTracking().ToListAsync();

            return categories.Select(c => new CategoryPublicDto(
                c.Id,
                RequestLanguage.Select(c.Name.NameAr, c.Name.NameEn),
                RequestLanguage.Select(c.Description?.DescriptionAr, c.Description?.DescriptionEn)))
                .ToList();
        }
        public async Task<Result<List<CategoryPublicDto>>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken)
        {
            var version = _cacheVersionService.GetVersion(CacheResources.Categories);
            var cacheKey = CacheKeyBuilder.Categories(version, RequestLanguage.Current);
            return await _cacheService.GetOrCreateAsync<List<CategoryPublicDto>>(cacheKey, x => GetDataAsync(request, cancellationToken));
        }
    }
}
