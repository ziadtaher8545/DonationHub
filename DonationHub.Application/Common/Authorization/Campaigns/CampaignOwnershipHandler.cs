using DonationHub.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace DonationHub.Application.Common.Authorization.Campaigns
{
    internal class CampaignOwnershipHandler : AuthorizationHandler<CampaignOwnershipRequirement, Campaign>
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, CampaignOwnershipRequirement requirement, Campaign resource)
        {
            if (context.User.IsInRole("Admin"))
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }
            if (!context.User.IsInRole("CampaignManager"))
                return Task.CompletedTask;
            var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(userId, out var currentUserId))
                return Task.CompletedTask;

            if (resource.CreatedByUserId == currentUserId)
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}
