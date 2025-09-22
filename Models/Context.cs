using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace MVC_SYSTEM.Models
{
    public class Context : DbContext
    {

        public virtual DbSet<Department> Departments { get; set; }
        public virtual DbSet<Instructor> Instructors { get; set; }
        public virtual DbSet<Course> Courses { get; set; }

        public DbSet<CourseResult> CourseResults { get; set; }
        public virtual DbSet<Trainee> Trainees { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            optionsBuilder.UseSqlServer("Data Source =.; Initial Catalog = MVC_SYSTEM; Integrated Security = True; Encrypt = False; Trust Server Certificate = True");
            base.OnConfiguring(optionsBuilder);
        }
    }
}
