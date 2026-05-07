using Microsoft.EntityFrameworkCore;
using first.models.entity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace first.models.context
{
    public class SchoolContext : IdentityDbContext<AppUser>
    {
        public SchoolContext(DbContextOptions<SchoolContext> options) : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Department> Departments { get; set; }
    }
}
