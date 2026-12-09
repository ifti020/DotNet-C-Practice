using Microsoft.EntityFrameworkCore;
using StudentEnrollmentMVC_CRUD.Models;

namespace StudentEnrollmentMVC_CRUD.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
            
        }


        public DbSet<Student> Students { get; set; }
    }
}
