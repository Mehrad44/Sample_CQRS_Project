using Final_LeoTravelManagment.Domain.Entities;
using Final_LeoTravelManagment.Domain.ValueObjects;
using Final_LeoTravelManagment.Infrastructre.EF.Config;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_LeoTravelManagment.Infrastructre.EF.Context
{
    internal sealed class WriteDbContext : DbContext
    {
        public DbSet<TravellerCheckList> TravelerCheckLists { get; set; }

        public WriteDbContext(DbContextOptions<WriteDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("TravelerCheckList");

            var configuration = new WriteConfiguration();
            modelBuilder.ApplyConfiguration<TravellerCheckList>(configuration);

            modelBuilder.ApplyConfiguration<TravelerItem>(configuration);
        }
    }
}
