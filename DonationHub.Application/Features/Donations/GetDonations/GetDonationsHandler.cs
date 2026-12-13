using AutoMapper;
using DonationHub.Application.Common.Caching;
using DonationHub.Application.Common.Pagination;
using DonationHub.Application.Dtos.Campaigns;
using DonationHub.Application.Dtos.Donations;
using DonationHub.Application.Interfaces;
using DonationHub.Application.Interfaces.Rpositories;
using DonationHub.Application.Specifications.Donations;
using DonationHub.Domain.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Donations.GetDonations
{
    internal class GetDonationsHandler : IRequestHandler<GetDonationsQuery, Result<PagedList<DonationDto>>>
    {
        private readonly IDonationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IDonationRepository _donationRepository;
        private readonly ICacheService _cacheService;
        private readonly ICacheVersionService _cacheVersionService;

        public GetDonationsHandler(IDonationDbContext context, IMapper mapper, IDonationRepository donationRepository, ICacheService cacheService, ICacheVersionService cacheVersionService)
        {
            _context = context;
            _mapper = mapper;
            _donationRepository = donationRepository;
            _cacheService = cacheService;
            _cacheVersionService = cacheVersionService;
        }

        public async Task<Result<PagedList<DonationDto>>> GetDataAsync(GetDonationsQuery request, CancellationToken cancellationToken)
        {
            //var donations = await _context.Donations.AsNoTracking().Include(d => d.Campaign).ToListAsync();
            var donationsResult = await _donationRepository.GetAllAsync(new DonationSpecification(request.Params), cancellationToken);
            var donations = donationsResult.Data.Items;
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


        public async Task<Result<PagedList<DonationDto>>> Handle(GetDonationsQuery request, CancellationToken cancellationToken)
        {
            var version = _cacheVersionService.GetVersion(CacheResources.Donations);
            var cacheKey = CacheKeyBuilder.DonationsList(version, request.Params.PageNumber, request.Params.PageSize, request.Params.CampaignId, request.Params.DonorId, request.Params.Status?.ToString(), request.Params.OrderBy, request.Params.Descending, request.Params.From, request.Params.To);
            return await _cacheService.GetOrCreateAsync<PagedList<DonationDto>>(cacheKey, x => GetDataAsync(request, cancellationToken));
        }

    }
}
