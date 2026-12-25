using ClinicSystem.Contexts;
using ClinicSystem.Entities;
using ClinicSystem.Repositorys.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Text;

namespace ClinicSystem.Repositorys.Classes
{
    public class GenaricRepo<TEntity, TKey> : IGenaricRepository<TEntity, TKey> where TEntity:BaseEntity<TKey>
    {
        private readonly ClinicDbContext dbcontext;

        public GenaricRepo(ClinicDbContext dbcontext)
                {
            this.dbcontext = dbcontext;
        }    
        
        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbcontext.Set<TEntity>().AsNoTracking().ToListAsync();
        }

        public  async Task<TEntity?> GetByIdAsync(TKey Id, CancellationToken ct = default)
        {
            return  await dbcontext.Set<TEntity>().FindAsync(Id,ct);
        }
        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
                await dbcontext.Set<TEntity>().AddAsync(entity, ct);
            return await dbcontext.SaveChangesAsync(ct);
        }

        public async Task<int> UpdateAsync(TEntity entity, CancellationToken ct = default)
        {
            dbcontext.Update(entity);
            return await dbcontext.SaveChangesAsync(ct);
        }
         public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            dbcontext.Remove(entity);
            return await dbcontext.SaveChangesAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> exp, CancellationToken ct = default)
        {
           return await dbcontext.Set<TEntity>().AnyAsync(exp, ct);
        }
    }
}
