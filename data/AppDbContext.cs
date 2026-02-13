using Microsoft.EntityFrameworkCore;

namespace azure_app_silviu_vs.wwwroot.data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)  
        {
            
        }

        public DbSet<Person> Persons { get; set; }
    }
}
