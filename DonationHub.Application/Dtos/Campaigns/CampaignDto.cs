using DonationHub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Dtos.Campaigns
{
    public record CampaignDto
        (Guid Id, string Title, string? Description, decimal GoalAmount, decimal RaiseAmount, string Currency, DateTimeOffset EndDate, CampaignStatus Status, string? BannerFilName, string CategoryName, Guid CategoryId, string CreatedByFullName, Guid UserId, string RowVersion, int ProgressPrecent, int DaysLeft)
    {

        


    }
}
