using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Entities;
using DonationHub.Domain.ValueObjects;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Domain.Tests.Entities
{
    public class DonationTests
    {
        [Theory]
        [InlineData(9.99)]
        [InlineData(0)]
        [InlineData(-5)]
        [InlineData(10_000.01)]
        public void CreateDonation_WhenAmountIsOutOfRange_ShouldReturnAmountOutOfRangeError(decimal amount)
        {
            // Arrange
            var money = Money.Create(amount).Data;
            var failureReason = "Test Failure";
            var receiptNumber = "12345";
            var receiptFileName = "receipt.pdf";
            var campaignId = Guid.NewGuid();
            var donorUserId = Guid.NewGuid();
            decimal maxAmount = 100;
            decimal minAmount = 10;
            // Act
            var actual = Donation.Create(money, failureReason, receiptNumber, receiptFileName, campaignId, donorUserId, maxAmount, minAmount);
            // Assert
            actual.IsSuccess.Should().BeFalse();
            actual.Error.Should().Be(DonationErrors.AmountOutOfRange);
        }

        //[Fact]
        //public void CreateDonation_WhenCampaignIsNotActive_ReturnCampaignNotActiveError()
        //{             // Arrange
        //    var amount = Money.Create(50).Data;
        //    var failureReason = "Test Failure";
        //    var receiptNumber = "12345";
        //    var receiptFileName = "receipt.pdf";
        //    var campaignId = Guid.NewGuid();
        //    var donorUserId = Guid.NewGuid();
        //    decimal maxAmount = 100;
        //    decimal minAmount = 10;
        //    // Act
        //    var actual = Donation.Create(amount, failureReason, receiptNumber, receiptFileName, campaignId, donorUserId, maxAmount, minAmount);
        //    // Assert
        //    actual.IsSuccess.Should().BeFalse();
        //    actual.Error.Should().Be(CampaignErrors.NotActive);
        //}


        [Fact]
        public void ChangeAmount_WhenIsNotPending_ReturnInvalidStateError()
        {
            // Arrange
            decimal maxAmount = 100;
            decimal minAmount = 10;
            var donation = Donation.Create(Money.Create(50).Data, null, null, null, Guid.NewGuid(), Guid.NewGuid(), maxAmount, minAmount).Data;
            donation.MakeSuccedded("12345", DateTimeOffset.UtcNow);
            var newAmount = Money.Create(60).Data;
            // Act
            var actual = donation.ChangeAmount(newAmount, maxAmount, minAmount);
            // Assert
            actual.IsSuccess.Should().BeFalse();
            actual.Error.Should().Be(DonationErrors.InvalidState);
        }


    }
}
