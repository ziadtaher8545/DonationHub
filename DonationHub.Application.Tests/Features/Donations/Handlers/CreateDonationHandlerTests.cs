using AutoMapper;
using DonationHub.Application.Common.Caching;
using DonationHub.Application.Common.Options;
using DonationHub.Application.Dtos.Donations;
using DonationHub.Application.Features.Donations.CreateDonation;
using DonationHub.Application.Interfaces;
using DonationHub.Application.Interfaces.Rpositories;
using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Entities;
using DonationHub.Domain.ValueObjects;
using FluentAssertions;
using Moq;


namespace DonationHub.Application.Tests.Features.Donations.Handlers
{
    public class CreateDonationHandlerTests
    {
        private readonly Mock<ICampaignRepository> _campaignRepository = new();
        private readonly Mock<TimeProvider> timeProvider = new();
        private Mock<DonationOptions> _donationOptions = new();
        private readonly Mock<IDonationRepository> _donationRepository = new();
        private readonly Mock<IUnitOfWork> _unitOfWork = new();
        private readonly Mock<IMapper> _mapper = new();
        private readonly Mock<ICacheInvalidationService> _cacheInvalidationService = new();
        private readonly CreateDonationHandler _handler;
        private readonly DateTimeOffset now;
        private Campaign CreateValidCampaign()
        {
            return Campaign.Create(new Title("Test", "Test"), null, Money.Create(100, "EGP").Data, DateTime.UtcNow.AddDays(10), null, Guid.NewGuid(), Guid.NewGuid(), now).Data!;
        }
        public CreateDonationHandlerTests()
        {
            _handler = new(_campaignRepository.Object, timeProvider.Object, Microsoft.Extensions.Options.Options.Create(new DonationOptions { MaxAmount = 1000, MinAmount = 10 }), _donationRepository.Object, _unitOfWork.Object, _mapper.Object, _cacheInvalidationService.Object);

            now = timeProvider.Object.GetUtcNow();
        }
        [Fact]
        public async Task Create_WhenDonationIsValid_ReturnSuccessAndStatusShouldBePending()
        {
            // Arrange
            var campaign = CreateValidCampaign();
            var command = new CreateDonationCommand(Guid.NewGuid(), Guid.NewGuid(), 100, "EGP");
            _campaignRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(Result<Campaign>.Success(campaign));
            _donationRepository.Setup(x => x.CreateAsync(It.IsAny<Donation>(), It.IsAny<CancellationToken>())).ReturnsAsync(Result.Success());
            _unitOfWork.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Result<int>.Success(1));

            _mapper.Setup(x => x.Map<DonationDto>(It.IsAny<Donation>())).Returns(new DonationDto { Id = Guid.NewGuid(), Amount = 100m, Currency = "EGP", Status = Domain.Enums.DonationStatus.Pending });


            // Act
            var actual = await _handler.Handle(command, CancellationToken.None);
            // Assert
            actual.IsSuccess.Should().BeTrue();
            actual.Data!.Status.Should().Be(Domain.Enums.DonationStatus.Pending);

        }

        [Fact]
        public void Create_WhenCampaignIsNotActive_ReturnNotActive()
        {
            // Arrange
            var campaign = CreateValidCampaign();
            campaign.Cancel(now);
            var command = new CreateDonationCommand(Guid.NewGuid(), Guid.NewGuid(), 100, "EGP");
            _campaignRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(Result<Campaign>.Success(campaign));
            // Act
            var actual = _handler.Handle(command, CancellationToken.None).Result;
            // Assert
            actual.IsFailure.Should().BeTrue();
            actual.Error.Should().Be(CampaignErrors.NotActive);
        }
    }
}
