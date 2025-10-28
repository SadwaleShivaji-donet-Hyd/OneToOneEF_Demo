using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace OneToOneEF_Demo.Models
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<Person> Persons { get; set; }
        public DbSet<Passport> Passports { get; set; }
    }
      
}
