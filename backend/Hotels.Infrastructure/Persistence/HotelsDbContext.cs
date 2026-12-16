using Hotels.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Hotels.Infrastructure.Persistence
{
    public class HotelsDbContext(DbContextOptions<HotelsDbContext> options) : DbContext(options)
    {
        public DbSet<Hotel> Hotels => Set<Hotel>();

        protected override void OnModelCreating(ModelBuilder modelBuider)
        {
            modelBuider.ApplyConfigurationsFromAssembly(typeof(HotelsDbContext).Assembly);
        }
    }
}
