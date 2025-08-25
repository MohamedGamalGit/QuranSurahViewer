using ForTest.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace ForTest.Data
{
    public class ProjectsDbContext : DbContext
    {
        public ProjectsDbContext(DbContextOptions<ProjectsDbContext> options)
            : base(options)
        {
        }

        public DbSet<PTask> Tasks { get; set; } = null!;
        public DbSet<Project> Projects { get; set; } = null!;
        public DbSet<SurahQuran> SurahQuran { get; set; } = null!;
        //public DbSet<User> Users { get; set; } = null!;
        
    }
}
