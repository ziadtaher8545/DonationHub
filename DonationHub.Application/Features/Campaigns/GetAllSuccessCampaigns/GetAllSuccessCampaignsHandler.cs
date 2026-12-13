using DonationHub.Application.Common.Pagination;
using DonationHub.Application.Dtos.Campaigns;
using DonationHub.Application.Interfaces;
using DonationHub.Application.Interfaces.Rpositories;
using DonationHub.Application.Interfaces.Services;
using DonationHub.Application.Specifications.Campaigns;
using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using DonationHub.Application.Localization;

namespace DonationHub.Application.Features.Campaigns.GetAllSuccessCampaigns
{
    internal class GetAllSuccessCampaignsHandler : IRequestHandler<GetAllSuccessCampaignsQuery, Result<PagedList<CampaignDto>>>
    {
        private readonly IDonationDbContext _context;
        private readonly IIdentityService _identityService;

        private readonly ICampaignRepository _campaignRepository;
        public GetAllSuccessCampaignsHandler(IDonationDbContext context, IIdentityService identityService, ICampaignRepository campaignRepository)
        {
            _context = context;
            _identityService = identityService;
            _campaignRepository = campaignRepository;
        }

        public async Task<Result<PagedList<CampaignDto>>> Handle(GetAllSuccessCampaignsQuery request, CancellationToken cancellationToken)
        {
            //var campaigns = await _context.Campaigns.Where(ca => ca.Status == CampaignStatus.Completed).AsNoTracking().Include(c => c.Category).ToListAsync(cancellationToken);
            var campaignsResult = await _campaignRepository.GetAllAsync(new CampaignSpecification(request.QueryParams, RequestLanguage.IsArabic), cancellationToken);
            var campaigns = campaignsResult.Data!.Items;
            var userIds = campaigns.Select(c => c.CreatedByUserId).Distinct().ToArray();

            var usersResult = await _identityService.GetUsersByIdsAsync(userIds);

            if (!usersResult.IsSuccess)
                return CampaignErrors.NotFound;

            var usersDictionary = usersResult.Data.ToDictionary(u => u.Id);

            var finalCampaigns = campaigns.Select(c =>
            {
                usersDictionary.TryGetValue(c.CreatedByUserId, out var user);
                var rowVersion = Convert.ToBase64String(c.RowVersion);
                var title = RequestLanguage.Select(c.Title.TitleAr, c.Title.TitleEn);
                var description = RequestLanguage.Select(c.Description?.DescriptionAr, c.Description?.DescriptionEn);
                var categoryName = RequestLanguage.Select(c.Category.Name.NameAr, c.Category.Name.NameEn);

                return new CampaignDto(c.Id, title, description, c.GoalAmount.Amount, c.RaiseAmount.Amount, c.GoalAmount.Currency, c.EndDate, c.Status, c.BannerFileName, categoryName, c.CategoryId, user?.FullName ?? "Unknown", c.CreatedByUserId, rowVersion, c.ProgressPrecent, c.DaysLeft);
            }).ToList();

            return new PagedList<CampaignDto>
            {
                Items = finalCampaigns,
                Page = campaignsResult.Data.Page,
                PageSize = finalCampaigns.Count,
                TotalCount = campaignsResult.Data.TotalCount,
                TotalPages = campaignsResult.Data.TotalPages
            };
        }
    }
}
