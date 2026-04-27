using Microsoft.EntityFrameworkCore;
using FinalProjectAPI.Models;

    namespace FinalProjectAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        { }
        public DbSet<Student> Students { get; set; }

        public DbSet<Hobby> Hobbies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>().HasData(new Student
            {
                Id = 1,
                FullName = "Brittany Jones",
                Program = "IT",
                Year = "Undergrad",
                FavoriteMajorCourse = "Computer Programming",
                FavoriteElectiveCourse = "Intro EVST"
            }
            );
            modelBuilder.Entity<Hobby>().HasData(new Hobby
            {
                Id = 1,
                Name = "Gaming",
                Frequency = "Weekly",
                SkillLevel = "Intermediate",
                FavoriteTool = "PC"
            }
            );

        }
    }
}
