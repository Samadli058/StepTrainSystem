using Microsoft.EntityFrameworkCore;
using StepAcademyTest2.Entities;

namespace StepAcademyTest2.DataAccess
{
    public class StepDbContext: DbContext
    {
        public DbSet<Region> Regions { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<Train> Trains { get; set; }
        public DbSet<Driver> Drivers { get; set; }
        public DbSet<Travel> Travels { get; set; }
        public DbSet<WaitPoint> WaitPoints { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        
        
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
                .UseSqlite("Data Source=TrainTicketSystem.db") 
                .UseLazyLoadingProxies();
        }
    }
}