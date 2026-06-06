using HMS.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace HMS.DAL.Data
{
    public class HMSDbContext : DbContext  // ← DbContext əlavə et
    {
        public HMSDbContext(DbContextOptions<HMSDbContext> options) : base(options)
        {
        }

        public DbSet<Hospital> Hospitals { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Doctor> Doctors { get; set; }  
    }
}