using CQRS_lib.Data;
using CQRS_lib.Models;
using CQRS_lib.Repos.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace CQRS_lib.Repos
{
    public class UnitOfWork : IUnitWork
    {
        
        public AppDbContext _context { get; private set; }

        public  IRepository<Item> Items { get; set; }

        public UnitOfWork(AppDbContext context) { 
            _context = context;
            Items = new MainRepository<Item>(context);
        }
       

        public int CommitChange()
        {
            return _context.SaveChanges();
        }

        public async Task<int> CommitChangeAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
