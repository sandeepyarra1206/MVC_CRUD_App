using Microsoft.EntityFrameworkCore;
namespace StudentApp116.Models
{
    public class StudentDbContext:DbContext
    {
        public StudentDbContext(DbContextOptions<StudentDbContext> options) : base(options)
        {
        }
        public DbSet<StudentApp> StudentsData { get; set; }
    
    }
}
