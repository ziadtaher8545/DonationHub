using AutoMapper;
using DonationHub.Application.Dtos.Donations;
using DonationHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Profiles
{
    internal class DonationProfile : Profile
    {
        public DonationProfile()
        {
            CreateMap<Donation, DonationDto>()
                .ForMember(dest => dest.Amount, opt => opt.MapFrom(src => src.Amount.Amount))
                .ForMember(dest => dest.Currency, opt => opt.MapFrom(src => src.Amount.Currency));
        }
    }
}
