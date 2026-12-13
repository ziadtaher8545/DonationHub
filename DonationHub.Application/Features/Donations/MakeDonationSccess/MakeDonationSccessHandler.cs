using DonationHub.Application.Common.Caching;
using DonationHub.Application.Interfaces;
using DonationHub.Application.Interfaces.Rpositories;
using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace DonationHub.Application.Features.Donations.MakeDonationSccess
{
    internal class MakeDonationSccessHandler : IRequestHandler<MakeDonationSccessCommand, Result>
    {
        private readonly IDonationRepository _donationRepository;
        private readonly ICampaignRepository _campaignRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly TimeProvider _timeProvider;
        private readonly IReceiptNumberGenerator _receiptNumberGenerator;
        private readonly ICacheInvalidationService _cacheInvalidationService;

        public MakeDonationSccessHandler(IDonationRepository donationRepository, ICampaignRepository campaignRepository, IUnitOfWork unitOfWork, TimeProvider timeProvider, IReceiptNumberGenerator receiptNumberGenerator, ICacheInvalidationService cacheInvalidationService)
        {
            _donationRepository = donationRepository;
            _campaignRepository = campaignRepository;
            _unitOfWork = unitOfWork;
            _timeProvider = timeProvider;
            _receiptNumberGenerator = receiptNumberGenerator;
            _cacheInvalidationService = cacheInvalidationService;
        }

        public async Task<Result> Handle(MakeDonationSccessCommand request, CancellationToken cancellationToken)
        {

            // get donation 
            var donationResult = await _donationRepository.GetByIdAsync(request.Id, cancellationToken);
            if (donationResult.IsFailure)
                return DonationErrors.NotFound;
            var donation = donationResult.Data;
            // check is not succeed
            if (donation.Status != DonationStatus.Pending)
                return DonationErrors.InvalidState;

            // Get Campaign
            var campaignResult = await _campaignRepository.GetByIdAsync(donation.CampaignId, cancellationToken);
            if (campaignResult.IsFailure)
                return CampaignErrors.NotFound;
            var campaign = campaignResult.Data;


            // Begin Transaction

            try
            {
                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                // make is succesd 
                var receiptNumber = await _receiptNumberGenerator.GenerateReceiptNumberAsync(cancellationToken);

                var makeSucceddedResult = donation.MakeSuccedded(receiptNumber, _timeProvider.GetUtcNow());
                if (makeSucceddedResult.IsFailure)
                {
                    await _unitOfWork.RollBackTransactionAsync(cancellationToken);

                    return makeSucceddedResult.Error!;
                }

                // update donation 
                var updateDonationResult = await _donationRepository.UpdateAsync(donation, cancellationToken);
                if (updateDonationResult.IsFailure)
                {
                    await _unitOfWork.RollBackTransactionAsync(cancellationToken);
                    return updateDonationResult.Error!;
                }
                // Change RaiseAmount in Campaign
                var increaseRaiseAmountResult = campaign!.IncreaseRaiseAmount(donation.Amount, _timeProvider.GetUtcNow());
                if (increaseRaiseAmountResult.IsFailure)
                {
                    await _unitOfWork.RollBackTransactionAsync(cancellationToken);

                    return increaseRaiseAmountResult.Error!;
                }
                // Update Campaign
                var updateCampaignResult = await _campaignRepository.UpdateAsync(campaign, cancellationToken);
                if (updateCampaignResult.IsFailure)
                {
                    await _unitOfWork.RollBackTransactionAsync(cancellationToken);
                    return updateCampaignResult.Error!;
                }





                // Save Changes
                var saveResult = await _unitOfWork.SaveChangesAsync(cancellationToken);
                if (saveResult.IsFailure)
                {
                    await _unitOfWork.RollBackTransactionAsync(cancellationToken);


                    return saveResult.Error!;
                }
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                _cacheInvalidationService.InvalidateResource(CacheResources.Donations);
                _cacheInvalidationService.InvalidateResource(CacheResources.CampaignLists);
                _cacheInvalidationService.InvalidateResource(CacheResources.CampaignDetails);

                // Return Result
                return Result.Success();
            }
            catch (DBConcurrencyException ex)
            {
                await _unitOfWork.RollBackTransactionAsync(cancellationToken);

                return CampaignErrors.ConcurrencyConflict;

            }
            catch (Exception ex)
            {
                await _unitOfWork.RollBackTransactionAsync(cancellationToken);
                return ValidationErrors.Failed;

            }


        }
    }
}
