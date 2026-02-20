using CQRS_lib.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CQRS_lib.Data
{
    public class AppDbContext :  DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Item>().HasData(
                new Item { Id = 1, Name = "Item1", price = 10.0 },
                new Item { Id = 2, Name = "Item2", price = 20.0 },
                new Item { Id = 3, Name = "Item3", price = 30.0 }
            );
        }
        public DbSet<Item> Items { get; set; }
    }
}
