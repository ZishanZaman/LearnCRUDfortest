using Microsoft.EntityFrameworkCore;

namespace LearnCRUDfortest.Models
{
    public class EmpDbContext : DbContext
    {
        public EmpDbContext(DbContextOptions options) :base(options)
        {
            
        }
        public DbSet<Employee> TechEmp { get; set; }

     
    }
}
