using Microsoft.EntityFrameworkCore;

namespace Task123
{
    internal class EslamFrontDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=.;Database=RouteTaskDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        

        public DbSet<Student> Students { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollments> Enrollments { get; set; }
        public DbSet<Classroom> Classrooms { get; set; }
        public DbSet<CourseSchedule> CourseSchedules { get; set; }
        public DbSet<Submissions> Submissions { get; set; }
        public DbSet<Assignment> assignments { get; set; }
       public DbSet<Exam> Exams { get; set; }
        public DbSet<ExamResults> ExamResults { get; set; }
        public DbSet<Libraries> Libraries { get; set; }
        public DbSet<Books> Books { get; set; }
        public DbSet<LibraryBook> LibraryBooks { get; set; }
        public DbSet<BookLoans> BookLoans { get; set; }
    }
}
