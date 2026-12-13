using AutoMapper;
using DonationHub.Application.Common.Caching;
using DonationHub.Application.Common.Options;
using DonationHub.Application.Dtos.Donations;
using DonationHub.Application.Interfaces;
using DonationHub.Application.Interfaces.Rpositories;
using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Entities;
using DonationHub.Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Donations.CreateDonation
{
    internal class CreateDonationHandler : IRequestHandler<CreateDonationCommand, Result<DonationDto>>
    {
        private readonly ICampaignRepository _campaignRepository;
        private readonly TimeProvider timeProvider;
        private DonationOptions _donationOptions;
        private readonly IDonationRepository _donationRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICacheInvalidationService _cacheInvalidationService;

        public CreateDonationHandler(ICampaignRepository campaignRepository, TimeProvider timeProvider, IOptions<DonationOptions> donationOptions, IDonationRepository donationRepository, IUnitOfWork unitOfWork, IMapper mapper, ICacheInvalidationService cacheInvalidationService)
        {
            _campaignRepository = campaignRepository;
            this.timeProvider = timeProvider;
            _donationOptions = donationOptions.Value;
            _donationRepository = donationRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cacheInvalidationService = cacheInvalidationService;
        }

        public async Task<Result<DonationDto>> Handle(CreateDonationCommand request, CancellationToken cancellationToken)
        {
            // find Campaign
            var campaignResult = await _campaignRepository.GetByIdAsync(request.CampaignId, cancellationToken);
            if (campaignResult.IsFailure)
                return CampaignErrors.NotFound;
            var campaign = campaignResult.Data;
            // Check is it Active 
            var checkResult = campaign.EnsureAcceptingDonation(timeProvider.GetUtcNow());
            if (checkResult.IsFailure)
                return checkResult.Error!;



            // check amount in range 
            // i can't use it because i make this validation in Factory Method of Donation
            if (request.Amount < _donationOptions.MinAmount || request.Amount > _donationOptions.MaxAmount)
                return DonationErrors.AmountOutOfRange;
            // create donation 
            var donationCreationResult = Donation.Create(Money.Create(request.Amount, request.Currency).Data!, null, null, null, request.CampaignId, request.DonorId, _donationOptions.MaxAmount, _donationOptions.MinAmount);
            if (donationCreationResult.IsFailure)
                return donationCreationResult.Error!;

            var donation = donationCreationResult.Data!;

            var result = await _donationRepository.CreateAsync(donation, cancellationToken);

            if (result.IsFailure) return result.Error!;
            // savechanges
            var saveResult = await _unitOfWork.SaveChangesAsync(cancellationToken);
            if (saveResult.IsFailure)
                return saveResult.Error!;

            _cacheInvalidationService.InvalidateResource(CacheResources.Donations);

            // return result
            var donationDto = _mapper.Map<DonationDto>(donation);

            return donationDto;
        }
    }
}
