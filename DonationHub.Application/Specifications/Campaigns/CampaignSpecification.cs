using DonationHub.Application.Dtos.Campaigns.Params;
using DonationHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace DonationHub.Application.Specifications.Campaigns;

public class CampaignSpecification : BaseSpecification<Campaign>
{





    public CampaignSpecification(CampaignQueryParams paramss, bool useArabicTitle) : base(c => (!paramss.CategoryId.HasValue || c.CategoryId == paramss.CategoryId)
                                                                            && (!paramss.Status.HasValue || c.Status == paramss.Status)
                                                                             && (string.IsNullOrEmpty(paramss.Title) || (useArabicTitle ? c.Title.TitleAr.Contains(paramss.Title) : c.Title.TitleEn.Contains(paramss.Title)))

                                                                                                                                            )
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

    public CampaignSpecification(SuccessCampaignQueryParams paramss, bool useArabicTitle) : base(c => (!paramss.CategoryId.HasValue || c.CategoryId == paramss.CategoryId)
                                                                           && (c.Status == paramss.Status)
                                                                            && (string.IsNullOrEmpty(paramss.Title) || (useArabicTitle ? c.Title.TitleAr.Contains(paramss.Title) : c.Title.TitleEn.Contains(paramss.Title)))

                                                                                                                                           )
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
