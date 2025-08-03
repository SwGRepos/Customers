using Customers.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Customers.Data
{
    public class DbContextClass : DbContext
    {
        protected readonly IConfiguration Configuration;
        public DbContextClass(IConfiguration configuration)
        {
            Configuration = configuration;
        }
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection"));
        }
        public DbSet<Models.Request> Request { get; set; }
        public DbSet<Status> Status { get; set; }
        public DbSet<Department> Department { get; set; }
    }
}
