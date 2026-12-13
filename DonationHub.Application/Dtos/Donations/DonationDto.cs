using DonationHub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Dtos.Donations
{
    public class DonationDto
    {
        public Guid Id { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = string.Empty;
        public DonationStatus Status { get; set; }
        public string? FailureReason { get; set; }
        public string? ReceiptNumber { get; set; }
        public string? ReceiptFileName { get; set; }


        public Guid CampaignId { get; set; }


        public Guid DonorUserId { get; set; }
        public DateTimeOffset EndDate { get; set; }
    }
}
