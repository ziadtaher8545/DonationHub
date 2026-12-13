using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Interfaces.Rpositories
{
    public interface IReceiptNumberGenerator
    {
        Task<string> GenerateReceiptNumberAsync(CancellationToken cancellationToken = default);
    }
}
