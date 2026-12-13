using DonationHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Interfaces.Services.Authoirzation
{
    public interface IDonationAuthorizationService
    {
        Task<bool> CanManageAsync(Donation donation);
    }
}
