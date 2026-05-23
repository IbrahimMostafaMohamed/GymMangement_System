using GymMangementDAL.Data.Contexts;
using GymMangementDAL.Entities;
using GymMangementDAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GymMangementDAL.Repositories.Classes
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity, new() 
    {
        private readonly GymDbContext _dbContext;

        // Ask CLR To Inject Object From GymDbContext
        public GenericRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<T>> GetAllAsync(Func<T, bool>? Condition = null)
        {
            if (Condition is null)  
                return await _dbContext.Set<T>().AsNoTracking().ToListAsync();
            else
                return _dbContext.Set<T>().AsNoTracking().Where(Condition).ToList();
        }

        public async Task<T?> GetById(int Id) => await _dbContext.Set<T>().FindAsync(Id);

        public async Task Add(T entity) => _dbContext.Set<T>().Add(entity);

        public async Task Delete(T entity) => _dbContext.Set<T>().Remove(entity);

        public async Task Update(T entity) => _dbContext.Set<T>().Update(entity);

    }
}