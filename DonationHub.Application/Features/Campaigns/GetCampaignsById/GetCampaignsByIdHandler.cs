using DonationHub.Application.Common.Caching;
using DonationHub.Application.Dtos.Campaigns;
using DonationHub.Application.Interfaces;
using DonationHub.Application.Interfaces.Services;
using DonationHub.Application.Localization;
using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.GetCampaignsById
{
    internal class GetCampaignsByIdHandler : IRequestHandler<GetCampaignsByIdQuery, Result<CampaignDto>>
    {
        private readonly IDonationDbContext _context;
        private readonly IIdentityService _identityService;
        private readonly ICacheService _cacheService;
        private readonly ICacheVersionService _cacheVersionService;

        public GetCampaignsByIdHandler(IDonationDbContext context, IIdentityService identityService, ICacheService cacheService, ICacheVersionService cacheVersionService)
        {
            _context = context;
            _identityService = identityService;
            _cacheService = cacheService;
            _cacheVersionService = cacheVersionService;
        }

        public async Task<Result<CampaignDto>> GetDataAsync(GetCampaignsByIdQuery request, CancellationToken cancellationToken)
        {
            var campaign = await _context.Campaigns.Include(ca => ca.Category).AsNoTracking()
                .FirstOrDefaultAsync(ca => ca.Id == request.Id, cancellationToken);
            if (campaign == null)
                return CampaignErrors.NotFound;
            var user = await _identityService.GetUserByIdAsync(campaign.CreatedByUserId, cancellationToken);
            if (!user.IsSuccess) return user.Error;
            var rowVersion = Convert.ToBase64String(campaign.RowVersion);
            var title = RequestLanguage.Select(campaign.Title.TitleAr, campaign.Title.TitleEn);
            var description = RequestLanguage.Select(campaign.Description?.DescriptionAr, campaign.Description?.DescriptionEn);
            var categoryName = RequestLanguage.Select(campaign.Category.Name.NameAr, campaign.Category.Name.NameEn);

            return new CampaignDto(campaign.Id, title, description, campaign.GoalAmount.Amount, campaign.RaiseAmount.Amount, campaign.GoalAmount.Currency, campaign.EndDate, campaign.Status, campaign.BannerFileName, categoryName, campaign.Category.Id, user.Data.FullName, campaign.CreatedByUserId, rowVersion, campaign.ProgressPrecent, campaign.DaysLeft);

        }
        public async Task<Result<CampaignDto>> Handle(GetCampaignsByIdQuery request, CancellationToken cancellationToken)
        {
            var version = _cacheVersionService.GetVersion(CacheResources.CampaignDetails);
            var cacheKey = CacheKeyBuilder.CampaignDetails(version, request.Id, RequestLanguage.Current);
            return await _cacheService.GetOrCreateAsync<CampaignDto>(cacheKey, x => GetDataAsync(request, cancellationToken));



        }
    }
}
