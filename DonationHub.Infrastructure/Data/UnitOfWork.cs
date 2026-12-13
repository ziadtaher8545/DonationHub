using DonationHub.Application.Interfaces;
using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Common.Results;
using DonationHub.Infrastructure.Data.AppDBContext;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.IdentityModel.Tokens.Experimental;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace DonationHub.Infrastructure.Data
{
    public class UnitOfWork : IUnitOfWork
    {

        private readonly DonationDBContext _context;
        private IDbContextTransaction? _transaction;

        public UnitOfWork(DonationDBContext context)
        {
            _context = context;
        }

        public async Task BeginTransactionAsync(CancellationToken ct = default)
        {

            _transaction = await _context.Database.BeginTransactionAsync(ct);
        }

        public async Task CommitTransactionAsync(CancellationToken ct = default)
        {
            if (_transaction is null)
                throw new InvalidOperationException("No transaction in progress.");
            await _transaction.CommitAsync(ct);
            await DisposeTransactionAsync();
        }

        public async Task RollBackTransactionAsync(CancellationToken ct = default)
        {
            if (_transaction is null) return;
            await _transaction.RollbackAsync(ct);
            await DisposeTransactionAsync();
        }

        private async Task DisposeTransactionAsync()
        {
            if (_transaction is null) return;
            await _transaction.DisposeAsync();
            _transaction = null;
        }
        public async Task<Result<int>> SaveChangesAsync(CancellationToken cancellationToken = default)
        {



            var result = await _context.SaveChangesAsync(cancellationToken);
            return result;

            //catch (DBConcurrencyException)
            //{
            //    return ValidationErrors.c;

            //}



        }
    }
}
