using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;

namespace PaginationExample.Helpers
{
    public static class QueryableExtensions
    {
        public static async Task<PaginatedResponse<TDto>> GetPagedAsync<TEntity, TDto>(
            this IQueryable<TEntity> query,
            IMapper mapper,
            int pageNumber = 1,
            int pageSize = 10)
            where TEntity : class
            where TDto : class
        {
            if (pageNumber <= 0) pageNumber = 1;
            if (pageSize <= 0) pageSize = 10;

            var totalRecords = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

            var data = await query
                .OrderBy(e => EF.Property<object>(e, "Id"))
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .AsNoTracking()
                .ProjectTo<TDto>(mapper.ConfigurationProvider)
                .ToListAsync();

            return new PaginatedResponse<TDto>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = totalPages,
                TotalRecords = totalRecords,
                Data = data
            };
        }
    }
}
