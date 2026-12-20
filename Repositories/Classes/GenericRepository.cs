using ClinicMangementSystem.Contexts;
using ClinicMangementSystem.Entities;
using ClinicMangementSystem.Repositories.Inrerfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ClinicMangementSystem.Repositories.Classes
{
    public class GenericRepository<TEntity, TKey>(ClinicDBContext context) : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            return await context.Set<TEntity>().AsNoTracking().ToListAsync(ct);

        }

        public async Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default)
        {
            return await context.Set<TEntity>().FindAsync(new object[] { id }, ct);

        }
        public async Task<int> AddAsync(TEntity entity, CancellationToken cancellationToken)
        {
            context.Add(entity);
            return await SaveSync(cancellationToken);
        }
        public async Task<int> UpdateAsync(TEntity entity, CancellationToken cancellationToken)
        {
            context.Update(entity);
            return await SaveSync(cancellationToken);
        }

        public async Task<int> DeleteAsync(TEntity entity, CancellationToken cancellationToken)
        {
            context.Remove(entity);
            return await SaveSync(cancellationToken);
        }
        private async Task<int> SaveSync(CancellationToken cancellationToken)
        {
            return await context.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicat, CancellationToken ct = default)
        {
            return await context.Set<TEntity>().AnyAsync(predicat, ct);
        }
    }
}
