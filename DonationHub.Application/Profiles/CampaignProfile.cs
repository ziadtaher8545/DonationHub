using AutoMapper;
using DonationHub.Application.Dtos.Campaigns;
using DonationHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Profiles
{
    internal class CampaignProfile : Profile
    {
        public CampaignProfile()
        {
            CreateMap<Campaign, CampaignFullDto>()
                .ForCtorParam(nameof(CampaignFullDto.TitleAr), opt => opt.MapFrom(src => src.Title.TitleAr))
                .ForCtorParam(nameof(CampaignFullDto.TitleEn), opt => opt.MapFrom(src => src.Title.TitleEn))
                .ForCtorParam(nameof(CampaignFullDto.DescriptionAr), opt => opt.MapFrom(src => src.Description == null ? null : src.Description.DescriptionAr))
                .ForCtorParam(nameof(CampaignFullDto.DescriptionEn), opt => opt.MapFrom(src => src.Description == null ? null : src.Description.DescriptionEn))
                .ForCtorParam(nameof(CampaignFullDto.GoalAmount), opt => opt.MapFrom(src => src.GoalAmount.Amount))
                .ForCtorParam(nameof(CampaignFullDto.RaiseAmount), opt => opt.MapFrom(src => src.RaiseAmount.Amount))
                .ForCtorParam(nameof(CampaignFullDto.Currency), opt => opt.MapFrom(src => src.GoalAmount.Currency))


                .ForCtorParam(nameof(CampaignFullDto.CategoryNameAr), opt => opt.MapFrom((src, context) => (string)context.Items["CategoryNameAr"]))
                .ForCtorParam(nameof(CampaignFullDto.CategoryNameEn), opt => opt.MapFrom((src, context) => (string)context.Items["CategoryNameEn"]))

                .ForCtorParam(nameof(CampaignFullDto.UserId), opt => opt.MapFrom(src => src.CreatedByUserId))

                .ForCtorParam(nameof(CampaignFullDto.RowVersion), opt => opt.MapFrom(src => Convert.ToBase64String(src.RowVersion)))

                .ForCtorParam(nameof(CampaignFullDto.CreatedByFullName), opt => opt.MapFrom((src, context) => context.Items.TryGetValue("CreatedByFullName", out var name) ? (string)name : string.Empty));
        }
    }
}
