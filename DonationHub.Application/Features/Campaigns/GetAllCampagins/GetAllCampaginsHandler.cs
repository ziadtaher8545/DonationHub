using DonationHub.Application.Common.Caching;
using DonationHub.Application.Common.Pagination;
using DonationHub.Application.Dtos.Campaigns;
using DonationHub.Application.Interfaces;
using DonationHub.Application.Interfaces.Rpositories;
using DonationHub.Application.Interfaces.Services;
using DonationHub.Application.Localization;
using DonationHub.Application.Specifications.Campaigns;
using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Entities;
using DonationHub.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.GetAllCampagins
{
    internal class GetAllCampaginsHandler : IRequestHandler<GetAllCampaginsQuery, Result<PagedList<CampaignDto>>>
    {
        private readonly IDonationDbContext _context;
        private readonly IIdentityService _identityService;
        private readonly ICampaignRepository _campaignRepository;
        private readonly ICacheService _cacheService;
        private readonly ICacheVersionService _cacheVersionService;

        public GetAllCampaginsHandler(IDonationDbContext context, IIdentityService identityService, ICampaignRepository campaignRepository, ICacheService cacheService, ICacheVersionService cacheVersionService)
        {
            _context = context;
            _identityService = identityService;
            _campaignRepository = campaignRepository;
            _cacheService = cacheService;
            _cacheVersionService = cacheVersionService;
        }

        private async Task<Result<PagedList<CampaignDto>>> GetData(GetAllCampaginsQuery request, CancellationToken cancellationToken)
        {
            #region neededForPerofrmance

            //var campagins = await _context.Campaigns.AsNoTracking().Include(ca => ca.Category).ToListAsync(cancellationToken);
            ////var usersFullnames = campagins.Select(async ca => new
            ////{
            ////    FullName = (await _identityService.GetUserByIdAsync(ca.CreatedByUserId)).Data.FullName
            ////});
            //List<CampaginDto> finalCampagins = [];
            //foreach (var campagin in campagins)
            //{
            //    var userFullName = await _identityService.GetUserByIdAsync(request.Id);
            //    if (!userFullName.IsSuccess)
            //        return CampaignErrors.NotFound;
            //    finalCampagins.Add(new CampaginDto(campagin.Id, campagin.Title, campagin.Description, campagin.GoalAmount, campagin.EndDate, campagin.BannerFileName, campagin.Category.Name, campagin.CategoryId, userFullName.Data.FullName, campagin.CreatedByUserId));
            //}
            #endregion


            var paramss = request.queryParams;
            var spec = new CampaignSpecification(paramss, RequestLanguage.IsArabic);

            var campaignsResult = await _campaignRepository.GetAllAsync(spec, cancellationToken);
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



        public async Task<Result<PagedList<CampaignDto>>> Handle(GetAllCampaginsQuery request, CancellationToken cancellationToken)
        {


            var version = _cacheVersionService.GetVersion(CacheResources.CampaignLists);
            var queryParams = request.queryParams;
            var cacheKey = CacheKeyBuilder.CampaignsList(version, RequestLanguage.Current, queryParams.PageNumber, queryParams.PageSize, queryParams.CategoryId, queryParams.Status.ToString(), queryParams.Title, queryParams.OrderBy, queryParams.Descending);


            return await _cacheService.GetOrCreateAsync<PagedList<CampaignDto>>(cacheKey, (obj) => GetData(request, cancellationToken));



        }
    }
}
