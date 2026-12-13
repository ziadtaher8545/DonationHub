using AutoMapper;
using DonationHub.Application.Common.Pagination;
using DonationHub.Application.Dtos.Donations;
using DonationHub.Application.Interfaces;
using DonationHub.Application.Interfaces.Rpositories;
using DonationHub.Application.Interfaces.Services.Authoirzation;
using DonationHub.Application.Specifications.Donations;
using DonationHub.Domain.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Donations.GetMyDonations
{
    internal class GetMyDonationsHandler : IRequestHandler<GetMyDonationsQuery, Result<PagedList<DonationDto>>>
    {
        private readonly ICurrentUserService _currentUserService;
        private readonly IDonationDbContext _context;
        private readonly IDonationRepository _donationRepository;
        private readonly IMapper _mapper;

        public GetMyDonationsHandler(ICurrentUserService currentUserService, IDonationDbContext context, IMapper mapper, IDonationRepository donationRepository)
        {
            _currentUserService = currentUserService;
            _context = context;
            _mapper = mapper;
            _donationRepository = donationRepository;
        }

        public async Task<Result<PagedList<DonationDto>>> Handle(GetMyDonationsQuery request, CancellationToken cancellationToken)
        {

            //var donations = await _context.Donations.AsNoTracking().Where(d => d.DonorUserId == _currentUserService.UserId).ToListAsync();
            var userId = _currentUserService.UserId.Value;
            var donationsResult = await _donationRepository.GetAllAsync(new DonationOfSpecificUserSpecification(request.Params, userId), cancellationToken);
            var donations = donationsResult.Data;
            var items = _mapper.Map<List<DonationDto>>(donations);
            return new PagedList<DonationDto>
            {
                Items = items,
                Page = donationsResult.Data.Page,
                PageSize = donationsResult.Data.PageSize,
                TotalCount = donationsResult.Data.TotalCount,
                TotalPages = donationsResult.Data.TotalPages
            };



        }
    }
}
