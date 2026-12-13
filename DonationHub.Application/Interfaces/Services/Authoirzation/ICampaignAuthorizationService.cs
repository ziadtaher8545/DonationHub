using DonationHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Interfaces.Services.Authoirzation
{
    public interface ICampaignAuthorizationService
    {
        Task<bool> CanManageAsync(Campaign campaign);
    }
}
