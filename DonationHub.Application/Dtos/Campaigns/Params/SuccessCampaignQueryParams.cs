using DonationHub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Dtos.Campaigns.Params
{
    public class SuccessCampaignQueryParams
    {
        public Guid? CategoryId { get; set; }
        public string? Title { get; set; }
        public CampaignStatus Status { get; } = CampaignStatus.Completed;
        public string? OrderBy { get; set; }
        public bool Descending { get; set; } = false;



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
