using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Task123
{
    //[PrimaryKey(nameof(ClassroomId),nameof(InstructorId),nameof(CourseId))]
    public class CourseSchedule
    {
        [Key]
        public int ScheduleId { get; set; }

        public int CourseId { get; set; }
        [ForeignKey(nameof(CourseId))]
        public Course Course { get; set; }

        public int InstructorId { get; set; }
        [ForeignKey(nameof(InstructorId))]
        public Instructor Instructor { get; set; }

        public int ClassroomId { get; set; }
        [ForeignKey(nameof(ClassroomId))]
        public Classroom Classroom { get; set; }

        public int DayOfWeek { get; set; }
        public TimeOnly StartDate { get; set; }
        public TimeOnly EndDate { get; set; }
    }
}
