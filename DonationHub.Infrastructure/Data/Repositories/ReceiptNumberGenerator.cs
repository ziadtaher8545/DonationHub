using DonationHub.Application.Interfaces.Rpositories;
using DonationHub.Infrastructure.Data.AppDBContext;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Infrastructure.Data.Repositories
{
    internal class ReceiptNumberGenerator : IReceiptNumberGenerator
    {
        private readonly DonationDBContext _context;
        private readonly TimeProvider _timeProvider;
        public ReceiptNumberGenerator(DonationDBContext context, TimeProvider timeProvider)
        {
            _context = context;
            _timeProvider = timeProvider;
        }

        public async Task<string> GenerateReceiptNumberAsync(CancellationToken cancellationToken = default)
        {


            var nextrow = await _context.Database.SqlQuery <long>($"SELECT NEXT VALUE FOR dbo.ReceiptNumberSeq AS [Value]").ToListAsync(cancellationToken);
            var next = nextrow[0];
            return $"DN-{_timeProvider.GetUtcNow().Year}-{next:D6}";

        }
    }
}
