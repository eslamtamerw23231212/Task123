using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Task123
{
    public class Course
    {
        public int CourseId { get; set; }
        public string Title { get; set; }
        public int Credits { get; set; }

        public int DeptId { get; set; }
        [ForeignKey(nameof(DeptId))]
        public Department Department { get; set; }

        public ICollection<CourseSchedule> CourseSchedules { get; set; }
        public ICollection<Enrollments> Enrollments { get; set; }
        //
        public Exam Exam { get; set; }
        //
        public int StId { get; set; }
        [ForeignKey(nameof(StId))]
        public Student Student { get; set; }
    }
}
