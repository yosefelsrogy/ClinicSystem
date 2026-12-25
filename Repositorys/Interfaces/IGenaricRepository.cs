using ClinicSystem.Entities;
using System.Linq.Expressions;

namespace ClinicSystem.Repositorys.Interfaces
{
    public interface IGenaricRepository<TEntity,TKey> where TEntity:BaseEntity<TKey>
    {
        Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default);
        Task<TEntity?> GetByIdAsync(TKey Id,CancellationToken ct = default);
        Task<int> AddAsync(TEntity entity,CancellationToken ct=default);
        Task<int> UpdateAsync(TEntity entity,CancellationToken ct=default);
        Task<int> DeleteAsync(TEntity entity,CancellationToken ct=default);
        Task<bool> AnyAsync(Expression<Func<TEntity, bool>> exp, CancellationToken ct = default);
    }
}
