using DonationHub.Application.Dtos.Campaigns;
using DonationHub.Application.Common.Caching;
using DonationHub.Application.Interfaces;
using DonationHub.Application.Interfaces.Rpositories;
using DonationHub.Application.Interfaces.Services;
using DonationHub.Application.Interfaces.Services.Authoirzation;
using DonationHub.Application.Specifications.Campaigns;
using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Common.Results;
using DonationHub.Domain.ValueObjects;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.UpdateCampaign
{
    internal class UpdateCampaignHandler : IRequestHandler<UpdateCampaignCommand, Result<CampaignFullDto>>
    {
        private readonly ICampaignRepository _campaignRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly TimeProvider _timeProvider;
        private readonly IIdentityService _identityService;
        private readonly ICurrentUserService _currentUser;
        private readonly ICampaignAuthorizationService _campaignAuthorization;
        private readonly ICacheInvalidationService _cacheInvalidationService;



        public UpdateCampaignHandler(ICampaignRepository campaignRepository, IUnitOfWork unitOfWork, TimeProvider timeProvider, IIdentityService identityService, ICampaignAuthorizationService campaignAuthorization, ICurrentUserService currentUser, ICacheInvalidationService cacheInvalidationService)
        {
            _campaignRepository = campaignRepository;
            _unitOfWork = unitOfWork;
            _timeProvider = timeProvider;
            _identityService = identityService;
            _campaignAuthorization = campaignAuthorization;
            _currentUser = currentUser;
            _cacheInvalidationService = cacheInvalidationService;
        }

        public async Task<Result<CampaignFullDto>> Handle(UpdateCampaignCommand request, CancellationToken cancellationToken)
        {
            //var campaignResult = await _campaignRepository.GetByIdAsync(request.Id);// should add spec to include category Navigation property that cause Null Exception
            // Authorize
            if (!_currentUser.isAuthinticated)
                return CampaignErrors.NotFound;











            var campaignResult = await _campaignRepository.GetByIdAsync(request.Id, cancellationToken);
            if (!campaignResult.IsSuccess)
                return CampaignErrors.NotFound;
            var campaign = campaignResult.Data;

            if (!await _campaignAuthorization.CanManageAsync(campaign))
                return CampaignErrors.NotActive;

            var moneyResult = Money.Create(request.GoalAmount, request.Currency);
            //if (!moneyResult.IsSuccess) return moneyResult.Error!;


            var res = campaign.Update(new Title(request.TitleAr, request.TitleEn), new Description(request.DescriptionAr, request.DescriptionEn),
                 moneyResult.Data!, request.EndDate, _timeProvider.GetUtcNow());
            if (!res.IsSuccess)
                return res.Error!;

            var user = await _identityService.GetUserByIdAsync(campaign.CreatedByUserId, cancellationToken);
            if (!user.IsSuccess) return user.Error!;
            var result = _campaignRepository.MakeCheckRowVersion(campaign, request.RowVersion);
            if (!result.IsSuccess)
                return result.Error;

            var resultUpdate = await _campaignRepository.UpdateAsync(campaign);
            if (!resultUpdate.IsSuccess) return resultUpdate.Error!;

            try
            {
                var saveResult = await _unitOfWork.SaveChangesAsync(cancellationToken);
                if (saveResult.IsFailure) return saveResult.Error!;
            }
            catch (DbUpdateConcurrencyException)
            {
                return CampaignErrors.ConcurrencyConflict;
            }
            _cacheInvalidationService.InvalidateResource(CacheResources.CampaignLists);
            _cacheInvalidationService.InvalidateResource(CacheResources.CampaignDetails);

            var rowVersion = Convert.ToBase64String(campaign.RowVersion);
            return new CampaignFullDto(campaign.Id, campaign.Title.TitleAr, campaign.Title.TitleEn, campaign.Description?.DescriptionAr, campaign.Description?.DescriptionEn, campaign.GoalAmount.Amount, campaign.RaiseAmount.Amount, campaign.GoalAmount.Currency, campaign.EndDate, campaign.Status, campaign.BannerFileName, campaign.Category.Name.NameAr, campaign.Category.Name.NameEn, campaign.CategoryId, user.Data.FullName, campaign.CreatedByUserId, rowVersion, campaign.ProgressPrecent, campaign.DaysLeft);

        }
    }
}
