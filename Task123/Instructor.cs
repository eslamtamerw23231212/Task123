// Instructor.cs
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Task123
{
    public class Instructor
    {
        public int InstructorId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }   // الأفضل تخليها string مش int
        public DateTime HireDate { get; set; }

        // كل مدرس بينتمي لقسم
        public int DeptId { get; set; }
        [ForeignKey(nameof(DeptId))]
        public Department Department { get; set; }

        // جدول وسيط للكورسات اللي بيدرسها
        public ICollection<CourseSchedule> CourseSchedules { get; set; } = new HashSet<CourseSchedule>();
    }
}
