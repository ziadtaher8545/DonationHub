using DonationHub.Application.Common.Authorization.Campaigns;
using DonationHub.Application.Common.Authorization.Donations;
using DonationHub.Application.Interfaces.Services.Authoirzation;
using DonationHub.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Infrastructure.Services.Autorization
{
    internal class DonationAuthorizationService : IDonationAuthorizationService
    {
        private readonly IAuthorizationService _authorizationService;
        private readonly ICurrentUserService _currentUserService;

        public DonationAuthorizationService(IAuthorizationService authorizationService, ICurrentUserService currentUserService)
        {
            _authorizationService = authorizationService;
            _currentUserService = currentUserService;
        }
        public async Task<bool> CanManageAsync(Donation donation)
        {

            var authResult = await _authorizationService.AuthorizeAsync(_currentUserService.User, donation, new DonationOwnershipRequirement());
            return authResult.Succeeded;

        }
    }
}
