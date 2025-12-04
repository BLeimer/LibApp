using LIb.Core.Common;
using LIb.Core.Extensions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Lib.Data.Repository
{
    public class Repository<TEntity> : IRepository<TEntity> where TEntity : class
    {
        private readonly AppDbContext _context;

        public Repository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(QueryParameters parameters = null)
        {
            var query = _context.Set<TEntity>().AsQueryable();

            if (parameters == null)
            {
                var propIsDeleted = typeof(TEntity).GetProperty("IsDeleted");

                if (propIsDeleted != null)
                {
                    query = query.Where(e =>
                        EF.Property<bool>(e, "IsDeleted") == false
                    );
                }
            }
            else
            {
                query = query.Take(parameters.PageSize);
                query = query.Skip((parameters.PageNumber - 1) * parameters.PageSize);
                if (!string.IsNullOrWhiteSpace(parameters.OrderBy))
                {
                    var propertyInfo = typeof(TEntity).GetProperty(parameters.OrderBy);

                    if (propertyInfo != null)
                    {
                        var parameter = Expression.Parameter(typeof(TEntity), "x");
                        var property = Expression.Property(parameter, propertyInfo);
                        var lambda = Expression.Lambda(property, parameter);

                        query = query.OrderBy(parameters.Desc ? $"{parameters.OrderBy} desc" : parameters.OrderBy);
                    }
                }

            }

            return await query.ToListAsync();
        }
        public async Task<TEntity?> GetByIdAsync(int id)
        {
            return await _context.Set<TEntity>().FindAsync(id);
        }

        public async Task AddAsync(TEntity item)
        {
            _context.Set<TEntity>().Add(item);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(TEntity item)
        {
            var entry = _context.Entry(item);

            var propUpdatedAt = typeof(TEntity).GetProperty("LastUpdatedAt");
            if (propUpdatedAt != null)
                propUpdatedAt.SetValue(item, DateTime.Now);

            entry.Property("LastUpdatedAt").IsModified = true;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Set<TEntity>().FindAsync(id);

            if (entity == null) return;

            var propIsDeleted = typeof(TEntity).GetProperty("IsDeleted");
            var propDeletedAt = typeof(TEntity).GetProperty("DeletedAt");

            if (propIsDeleted != null && propDeletedAt != null)
            {
                propIsDeleted.SetValue(entity, true);
                propDeletedAt.SetValue(entity, DateTime.UtcNow);

                _context.Set<TEntity>().Update(entity);
            }
            else
            {
                _context.Set<TEntity>().Remove(entity);
            }

            await _context.SaveChangesAsync();
        }

    }
}
