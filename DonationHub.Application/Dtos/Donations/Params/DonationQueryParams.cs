using DonationHub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Dtos.Donations.Params
{
    public class DonationQueryParams
    {
        public DonationStatus? Status { get; set; }
        public Guid? CampaignId { get; set; }
        public Guid? DonorId { get; set; }
        public DateTimeOffset? From { get; set; }
        public DateTimeOffset? To { get; set; }
        public string? OrderBy { get; set; }
        public bool Descending { get; set; }
        private int _pageNumber = 1;
        public int PageNumber
        {
            get => _pageNumber;
            set
            {
                _pageNumber = value < 1 ? 1 : value;
            }
        }
        private int _pageSize = 20;
        private const int _maxSize = 50;
        private const int _minSize = 20;

        public int PageSize
        {
            get { return _pageSize; }
            set { _pageSize = Math.Max(_minSize, Math.Min(_maxSize, value)); }
        }

    }
}
