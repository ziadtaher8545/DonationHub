using AutoMapper;
using DonationHub.Application.Dtos.Campaigns;
using DonationHub.Application.Common.Caching;
using DonationHub.Application.Interfaces;
using DonationHub.Application.Interfaces.Rpositories;
using DonationHub.Application.Interfaces.Services;
using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Entities;
using DonationHub.Domain.ValueObjects;
using MediatR;

namespace DonationHub.Application.Features.Campaigns.CreateCampaign
{
    internal class CreateCampaignHandler : IRequestHandler<CreateCampaignCommand, Result<CampaignFullDto>>
    {
        private readonly ICampaignRepository _campignRepository;
        private readonly IIdentityService _identityService;
        private readonly TimeProvider _timeProvider;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICacheInvalidationService _cacheInvalidationService;

        public CreateCampaignHandler(ICampaignRepository campignRepository, TimeProvider timeProvider, IIdentityService identityService, IUnitOfWork unitOfWork, ICategoryRepository categoryRepository, IMapper mapper, ICacheInvalidationService cacheInvalidationService)
        {
            _campignRepository = campignRepository;
            _timeProvider = timeProvider;
            _identityService = identityService;
            _unitOfWork = unitOfWork;
            this._categoryRepository = categoryRepository;
            _mapper = mapper;
            _cacheInvalidationService = cacheInvalidationService;
        }
       

        public async Task<Result<CampaignFullDto>> Handle(CreateCampaignCommand request, CancellationToken cancellationToken)
        {
            var user = await _identityService.GetUserByEmailAsync(request.Email);
            if (!user.IsSuccess)
                return user.Error!;

            var moneyResult = Money.Create(request.GoalAmount, request.Currency);
            //if (!moneyResult.IsSuccess) return moneyResult.Error!;

            var iscategoryExist = await _categoryRepository.GetByIdAsync(request.CategoryId);
            if (iscategoryExist.IsFailure)
                return CategoryErrors.NotFound!;

            var campignResult = Campaign.Create(new Title(request.TitleAr, request.TitleEn), request.DescriptionAr is null && request.DescriptionEn is null ? null : new Description(request.DescriptionAr ?? string.Empty, request.DescriptionEn ?? string.Empty), moneyResult.Data, request.EndDate, request.BnnerFileName, request.CategoryId, user.Data.Id, _timeProvider.GetUtcNow());
            if (!campignResult.IsSuccess)
                return campignResult.Error!;
            var createResult = await _campignRepository.CreateAsync(campignResult.Data!, cancellationToken);
            if (createResult.IsFailure) return createResult.Error!;
            var resultSave = await _unitOfWork.SaveChangesAsync(cancellationToken);
            if (resultSave.IsFailure) return resultSave.Error!;

            _cacheInvalidationService.InvalidateResource(CacheResources.CampaignLists);
            _cacheInvalidationService.InvalidateResource(CacheResources.CampaignDetails);

            var campaign = campignResult.Data;

            return _mapper.Map<CampaignFullDto>(campaign, opt =>
            {
                opt.Items["CreatedByFullName"] = user.Data.FullName;
                opt.Items["CategoryNameAr"] = iscategoryExist.Data!.Name.NameAr;
                opt.Items["CategoryNameEn"] = iscategoryExist.Data!.Name.NameEn;
            });
        }
    }
}
