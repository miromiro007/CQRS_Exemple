using CQRS_lib.Data;
using CQRS_lib.Repos.Base;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace CQRS_lib.Repos
{
    public class MainRepository<T> : IRepository<T> where T : class
    {
        private readonly AppDbContext _context;

        public MainRepository(AppDbContext context)
        {
            _context = context;
        }


        public async Task<T> SelectOne(Expression<Func<T, bool>> predicate)
        {
            return await _context.Set<T>().FirstOrDefaultAsync(predicate);
        }

        public async Task<IEnumerable<T>> SelectMany(Expression<Func<T, bool>> predicat)
        {
            return await _context.Set<T>().Where(predicat).ToListAsync();
        }


        public async Task AddRangeAsync(IEnumerable<T> entities)
        {
            await _context.Set<T>().AddRangeAsync(entities);
        }

        public async Task AddAsync(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
        }

        public Task Delete(IEnumerable<T> ienumerable)
        {
            _context.Set<T>().RemoveRange(ienumerable);
            return Task.CompletedTask;
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Set<T>().FindAsync(id);
            if (entity != null)
            {
                _context.Set<T>().Remove(entity);
            }
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return  await Task.FromResult(_context.Set<T>().AsEnumerable());
        }

        public async Task<IEnumerable<T>> GetAllAsync(params string[] includes)
        {
            IQueryable<T> query = _context.Set<T>();

            foreach (var include in includes)
            {
                query = query.Include(include);

            }

            return await Task.FromResult(query.AsEnumerable());
        }
        public async  Task<T> TfindByIdAsync(int id)
        {
            return await  _context.Set<T>().FindAsync(id).AsTask();
        }

        public  Task Update(IEnumerable<T> entities)
        {
            _context.UpdateRange(entities);
            return  Task.CompletedTask;
        }

        public Task UpdateAsync(T entity)
        {
            _context.Set<T>().Update(entity);
            return Task.CompletedTask;
        }

        Task IRepository<T>.Add(IEnumerable<T> entities)
        {
            _context.Set<T>().AddRange(entities);
            return Task.CompletedTask;
        }

        public  T TfindById(int id)
        {
            return   _context.Set<T>().Find(id);
        }

        public Task<T> GetBYIdAsync(int id)
        {
            return _context.Set<T>().FindAsync(id).AsTask();
        }

        // Synchronous methods
        public void Add(T entity)
        {
            _context.Set<T>().Add(entity);
        }

        public List<T> GetAll()
        {
            return _context.Set<T>().ToList();
        }
    }
}

