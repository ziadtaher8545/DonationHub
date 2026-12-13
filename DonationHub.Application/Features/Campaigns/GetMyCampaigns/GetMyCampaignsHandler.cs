using DonationHub.Application.Common.Pagination;
using DonationHub.Application.Dtos.Campaigns;
using DonationHub.Application.Interfaces;
using DonationHub.Application.Interfaces.Rpositories;
using DonationHub.Application.Interfaces.Services;
using DonationHub.Application.Interfaces.Services.Authoirzation;
using DonationHub.Application.Specifications.Campaigns;
using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.GetMyCampaigns
{
    internal class GetMyCampaignsHandler : IRequestHandler<GetMyCampaignsQuery, Result<PagedList<CampaignFullDto>>>
    {

        private readonly ICurrentUserService _currentUser;
        private readonly IDonationDbContext _context;
        private readonly IIdentityService _identityService;
        private readonly ICampaignRepository _campaignRepository;

        public GetMyCampaignsHandler(ICurrentUserService currentUser, IDonationDbContext context, IIdentityService identityService, ICampaignRepository campaignRepository)
        {
            _currentUser = currentUser;
            _context = context;
            _identityService = identityService;
            _campaignRepository = campaignRepository;
        }

        public async Task<Result<PagedList<CampaignFullDto>>> Handle(GetMyCampaignsQuery request, CancellationToken cancellationToken)
        {
            // Authorize
            if (!_currentUser.isAuthinticated)
                return CampaignErrors.NotFound;
            var userid = _currentUser.UserId;
            //var campaigns = await _context.Campaigns.AsNoTracking().Include(c => c.Category).Where(c => c.CreatedByUserId == userid).ToListAsync();
            var usersResult = await _identityService.GetUserByIdAsync(userid.Value);
            var campaignsResult = await _campaignRepository.GetAllAsync(new CampaignOfSpecificUserSpecification(request.QueryParams, usersResult.Data.Id), cancellationToken);
            var campaigns = campaignsResult.Data.Items;

            var fullname = usersResult.Data.FullName;

            var finalCampaigns = campaigns.Select(c =>
            {
                var rowVersion = Convert.ToBase64String(c.RowVersion);
                return new CampaignFullDto(c.Id, c.Title.TitleAr, c.Title.TitleEn, c.Description?.DescriptionAr, c.Description?.DescriptionEn, c.GoalAmount.Amount, c.RaiseAmount.Amount, c.GoalAmount.Currency, c.EndDate, c.Status, c.BannerFileName, c.Category.Name.NameAr, c.Category.Name.NameEn, c.CategoryId, fullname, usersResult.Data.Id, rowVersion, c.ProgressPrecent, c.DaysLeft);
            }).ToList();
            return new PagedList<CampaignFullDto>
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
