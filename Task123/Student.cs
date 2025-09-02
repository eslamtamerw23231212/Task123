using System.ComponentModel.DataAnnotations.Schema;

namespace Task123
{
    public class Student
    {
        public int StudentId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public int Phone { get; set; }
        public DateTime BirthDate { get; set; }
        public string Address { get; set; }

        public int DepartmentId { get; set; }
        [ForeignKey(nameof(DepartmentId))]
        public Department Department { get; set; }

        public ICollection<Enrollments> Enrollments { get; set; }
        //
        public ExamResults ExamResults { get; set; }
        //
        public BookLoans BookLoans { get; set; }
        //
        public ICollection<Books> books = new HashSet<Books>();
        //
        public ICollection<Course> courses = new HashSet<Course>();
    }
}
