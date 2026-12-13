using DonationHub.Application.Common.Authorization;
using DonationHub.Application.Common.Authorization.Campaigns;
using DonationHub.Application.Interfaces.Rpositories;
using DonationHub.Application.Interfaces.Services.Authoirzation;
using DonationHub.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Infrastructure.Services.Autorization
{
    internal class CampaignAuthorizationService : ICampaignAuthorizationService

    {
        private readonly IAuthorizationService _authorizationService;
        private readonly ICurrentUserService _currentUserService;

        public CampaignAuthorizationService(
            IAuthorizationService authorizationService,
            ICurrentUserService currentUserService)
        {
            _authorizationService = authorizationService;
            _currentUserService = currentUserService;
        }
        public async Task<bool> CanManageAsync(Campaign campaign)
        {

            var authResult = await _authorizationService.AuthorizeAsync(_currentUserService.User, campaign, new CampaignOwnershipRequirement());
            return authResult.Succeeded;

        }
    }
}
