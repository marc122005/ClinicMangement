using ClinicMangementSystem.Entities;
using System.Linq.Expressions;

namespace ClinicMangementSystem.Repositories.Inrerfaces
{
    public interface IGenericRepository<TEntity , TKey> where TEntity : BaseEntity<TKey>
    {
        Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancellationToken);
        Task<TEntity?> GetByIdAsync(TKey id, CancellationToken cancellationToken);
        Task<int> AddAsync(TEntity entity, CancellationToken cancellationToken);
        Task<int> UpdateAsync(TEntity entity, CancellationToken cancellationToken);
        Task<int> DeleteAsync(TEntity entity, CancellationToken cancellationToken);
        Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicat, CancellationToken ct = default);

    }
}
