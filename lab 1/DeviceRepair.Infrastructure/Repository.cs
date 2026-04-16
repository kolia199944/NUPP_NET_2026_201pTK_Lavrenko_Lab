using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DeviceRepair.Infrastructure
{
    public class Repository<T> where T : class
    {
        private readonly DeviceRepairContext _context;
        private readonly DbSet<T> _dbSet;

        public Repository(DeviceRepairContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public async Task CreateAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync(); // Зберігаємо відразу (не дуже ефективно, але для лаби піде)
        }

        public async Task<IEnumerable<T>> ReadAllAsync()
        {
            return await _dbSet.ToListAsync();
        }
    }
}