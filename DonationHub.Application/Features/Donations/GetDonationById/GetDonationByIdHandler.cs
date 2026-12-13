using AutoMapper;
using DonationHub.Application.Dtos.Donations;
using DonationHub.Application.Interfaces;
using DonationHub.Application.Interfaces.Services.Authoirzation;
using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Donations.GetDonationById
{
    internal class GetDonationByIdHandler : IRequestHandler<GetDonationByIdQuery, Result<DonationDto>>
    {

        private readonly IDonationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUserService;
        private readonly IDonationAuthorizationService _donationAuthorizationService;

        public GetDonationByIdHandler(IDonationDbContext context, IMapper mapper, ICurrentUserService currentUserService, IDonationAuthorizationService donationAuthorizationService)
        {
            _context = context;
            _mapper = mapper;
            _currentUserService = currentUserService;
            _donationAuthorizationService = donationAuthorizationService;
        }

        public async Task<Result<DonationDto>> Handle(GetDonationByIdQuery request, CancellationToken cancellationToken)
        {
            // authorize
            if (!_currentUserService.isAuthinticated)
                return DonationErrors.NotFound;


            var donation = await _context.Donations.Include(d => d.Campaign).FirstOrDefaultAsync(d => d.Id == request.Id, cancellationToken);
            if (donation == null) return DonationErrors.NotFound;
            var canMangeResult = await _donationAuthorizationService.CanManageAsync(donation);

            if (!canMangeResult)
                return DonationErrors.NotFound;
            if (donation == null) return DonationErrors.NotFound;
            return _mapper.Map<DonationDto>(donation);



        }
    }
}
