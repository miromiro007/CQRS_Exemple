using System;
using System.Collections.Generic;
using System.Text;
using System.Linq.Expressions;
using CQRS_lib.Models;

namespace CQRS_lib.Repos.Base
{
    public interface IRepository<T> where T : class
    {
        Task<T> SelectOne(Expression<Func<T, bool>> predicate);
        Task<IEnumerable<T>> SelectMany(Expression<Func<T, bool>> predicate);

        Task<T> GetBYIdAsync(int id);

        Task<IEnumerable<T>> GetAllAsync();

        Task<IEnumerable<T>> GetAllAsync(params string[] includes);

        Task AddAsync(T entity);


        Task UpdateAsync(T entity);

        Task DeleteAsync(int id);

        Task Add(IEnumerable<T> entities);

        Task Update(IEnumerable<T> entities);

        Task Delete(IEnumerable<T> ienumerable);


        // Synchronous methods
        void Add(T entity);
        List<T> GetAll();
        
    }
}
