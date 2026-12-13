using DonationHub.Application.Common.Caching;
using DonationHub.Application.Interfaces;
using DonationHub.Application.Interfaces.Rpositories;
using DonationHub.Application.Interfaces.Services.Authoirzation;
using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.DeleteCampaign
{
    internal class DeleteCampaignHandler : IRequestHandler<DeleteCampaignCommand, Result>
    {
        private readonly ICampaignRepository _campaignRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;
        private readonly ICampaignAuthorizationService _campaignAuthorizationService;
        private readonly ICacheInvalidationService _cacheInvalidationService;

        public DeleteCampaignHandler(ICampaignRepository campaignRepository, IUnitOfWork unitOfWork, ICurrentUserService currentUser, ICampaignAuthorizationService authorizationService, ICacheInvalidationService cacheInvalidationService)
        {
            _campaignRepository = campaignRepository;
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _campaignAuthorizationService = authorizationService;
            _cacheInvalidationService = cacheInvalidationService;
        }

        public async Task<Result> Handle(DeleteCampaignCommand request, CancellationToken cancellationToken)
        {
            if (!_currentUser.isAuthinticated)
                return CampaignErrors.NotFound;
            var campaign = await _campaignRepository.GetByIdAsync(request.Id, cancellationToken);
            if (!campaign.IsSuccess) return campaign.Error!;
            if (!await _campaignAuthorizationService.CanManageAsync(campaign.Data))
                return CampaignErrors.NotFound;
            var result = _campaignRepository.Delete(campaign.Data);
            if (result.IsFailure) return result.Error!;

            var resultSave = await _unitOfWork.SaveChangesAsync(cancellationToken);
            if (resultSave.IsFailure) return resultSave.Error!;

            _cacheInvalidationService.InvalidateResource(CacheResources.CampaignLists);
            _cacheInvalidationService.InvalidateResource(CacheResources.CampaignDetails);
            return Result.Success();

        }
    }
}
