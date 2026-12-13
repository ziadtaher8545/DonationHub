using DonationHub.Application.Dtos.Campaigns.Params;
using DonationHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace DonationHub.Application.Specifications.Campaigns
{
    public class CampaignOfSpecificUserSpecification : BaseSpecification<Campaign>
    {

        public CampaignOfSpecificUserSpecification(CampaignQueryParams paramss, Guid userId) : base(c => c.CreatedByUserId == userId)
        {
            AddInclude(c => c.Category);

            if (!string.IsNullOrWhiteSpace(paramss.OrderBy))
            {

                switch (paramss.OrderBy?.ToLower(), paramss.Descending)
                {
                    case ("enddate", false):
                        AddOrderBy(c => c.EndDate);
                        break;

                    case ("enddate", true):
                        AddOrderByDesc(c => c.EndDate);
                        break;

                    case ("raiseamount", false):
                        AddOrderBy(c => c.RaiseAmount.Amount);
                        break;

                    case ("raiseamount", true):
                        AddOrderByDesc(c => c.RaiseAmount.Amount);
                        break;

                    case ("createddate", false):
                        AddOrderBy(c => c.CreatedAt);
                        break;

                    case ("createddate", true):
                        AddOrderByDesc(c => c.CreatedAt);
                        break;

                    default:
                        AddOrderByDesc(c => c.CreatedAt);
                        break;
                }
                AddThenOrdreBy(c => c.Id);

            }
            AddPagination(paramss.PageSize, paramss.PageNumber);

        }

    }
}
