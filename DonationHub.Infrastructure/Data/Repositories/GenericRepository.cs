using DonationHub.Application.Common.Pagination;
using DonationHub.Application.Interfaces.Rpositories;
using DonationHub.Application.Specifications;
using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Entities;
using DonationHub.Infrastructure.Data.AppDBContext;
using DonationHub.Infrastructure.Data.Specifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens.Experimental;

namespace DonationHub.Infrastructure.Data.Repositories
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity

    {
        protected readonly DonationDBContext _context;

        public GenericRepository(DonationDBContext context)
        {
            _context = context;
        }

        public async Task<Result> CreateAsync(TEntity entity, CancellationToken ct = default)
        {
            var result = await _context.AddAsync(entity, ct);
            if (result == null) return ValidationErrors.Failed;
            return Result.Success();



        }



        public async Task<Result<IEnumerable<TEntity>>> GetAllAsync(CancellationToken ct = default)
        => await _context.Set<TEntity>().AsNoTracking().ToListAsync(ct);

        public async Task<Result<PagedList<TEntity>>> GetAllAsync(ISpecification<TEntity> spec, CancellationToken ct = default)
        {
            var baseQuery = _context.Set<TEntity>().AsNoTracking();
            var filteredAndOrderedQuery = SpecificationEvaluator.ApplyFilterAndOrderOnQuery(baseQuery, spec);
            var paginatedQuery = SpecificationEvaluator.ApplyPaginationOnQuery(filteredAndOrderedQuery, spec);

            var items = await paginatedQuery.ToListAsync(ct);
            var page = spec.Skip / spec.Take + 1;
            var pageSize = spec.Take;
            var totalCount = await filteredAndOrderedQuery.CountAsync(ct);
            var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);
            return new PagedList<TEntity>
            {
                Items = items,
                Page = page,
                PageSize = items.Count,
                TotalCount = totalCount,
                TotalPages = totalPages
            };


        }

        public async Task<Result<TEntity>> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var entity = await _context.Set<TEntity>().AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, ct);
            if (entity == null)
                return ValidationErrors.Failed;
            return entity;
        }

        public async Task<Result<TEntity>> GetByIdAsync(Guid id, ISpecification<TEntity> spec, CancellationToken ct = default)
        {
            var baseQuery = _context.Set<TEntity>().AsNoTracking();
            var fullQuery = SpecificationEvaluator.ApplyFilterAndOrderOnQuery(baseQuery, spec);

            var entity = await fullQuery.FirstOrDefaultAsync(e => e.Id == id, ct);

            if (entity == null)
                return ValidationErrors.Failed;
            return entity;
        }

        public async Task<Result> UpdateAsync(TEntity entity, CancellationToken ct = default)
        {
            var result = _context.Set<TEntity>().Update(entity);
            if (result == null)
                return ValidationErrors.Failed;
            return Result.Success();
        }


    }
}
