using DonationHub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Dtos.Campaigns
{
    public record CampaignFullDto
         (Guid Id, string TitleAr, string TitleEn, string? DescriptionAr, string? DescriptionEn, decimal GoalAmount, decimal RaiseAmount, string Currency, DateTimeOffset EndDate, CampaignStatus Status, string? BannerFileName, string CategoryNameAr, string CategoryNameEn, Guid CategoryId, string CreatedByFullName, Guid UserId, string RowVersion, int ProgressPrecent, int DaysLeft)
    {



    }
}

