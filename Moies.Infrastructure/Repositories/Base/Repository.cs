using Microsoft.EntityFrameworkCore;
using Movies.Core.Entities.Base;
using Movies.Core.Repositories.Base;
using Movies.Infrastructure.Data;

namespace Movies.Infrastructure.Repositories.Base
{
      public class Repository<T> : IRepository<T> where T : Entity
    {
        private readonly MovieContext _movieContext;
        public Repository(MovieContext movieContext)
        {
            _movieContext = movieContext;
        }
        public async Task<T> AddAsync(T entity)
        {
            await _movieContext.Set<T>().AddAsync(entity);
            await _movieContext.SaveChangesAsync();
            return entity;
        }

        public async Task DeleteAsync(T entity)
        {
            var existingEntity = await _movieContext.Set<T>().FindAsync(entity.Id);
            if (existingEntity != null)
            {
                _movieContext.Set<T>().Remove(existingEntity);
                await _movieContext.SaveChangesAsync();
            }
            
        }

        public async Task<IReadOnlyList<T>> GetAllAsync()
        {
            return await _movieContext.Set<T>().ToListAsync();
        
        }

        public async Task<T> GetByIdAsync(int id)
        {
            return await _movieContext.Set<T>().FindAsync(id);
        }

        public async Task UpdateAsync(T entity)
        {
          
                _movieContext.Entry(entity).State = EntityState.Modified;
            //_movieContext.Set<T>().Update(entity);
                await _movieContext.SaveChangesAsync();
            
        }
    }
}
