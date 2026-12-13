using DonationHub.Application.Dtos.Donations.Params;
using DonationHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Specifications.Donations
{
    public class DonationOfSpecificUserSpecification : BaseSpecification<Donation>
    {
        public DonationOfSpecificUserSpecification(DonationOfSpecificUserParams paramss, Guid donorId) : base(x =>
                                                                             (!paramss.Status.HasValue || x.Status == paramss.Status) &&
                                                                             (!paramss.CampaignId.HasValue || x.CampaignId == paramss.CampaignId) &&
                                                                             (x.DonorUserId == donorId) &&
                                                                             (!paramss.From.HasValue || x.CreatedAt >= paramss.From) &&
                                                                             (!paramss.To.HasValue || x.CreatedAt <= paramss.To))
        {
            AddInclude(d => d.Campaign);

            if (!string.IsNullOrWhiteSpace(paramss.OrderBy))
            {

                switch (paramss.OrderBy?.ToLower(), paramss.Descending)
                {


                    case ("createddate", true):
                        AddOrderByDesc(c => c.CreatedAt);
                        break;

                    case ("amount", false):
                        AddOrderBy(c => c.Amount.Amount);
                        break;

                    case ("amount", true):
                        AddOrderByDesc(c => c.Amount.Amount);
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
