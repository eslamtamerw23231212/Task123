// Department.cs
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Task123
{
    public class Department
    {
        public int DepartmentId { get; set; }
        public string Name { get; set; }
        public string OfficeLocation { get; set; }

        // قسم له رئيس قسم (اختياري)
        public int? HeadOfDepartmentId { get; set; }
        [ForeignKey(nameof(HeadOfDepartmentId))]
        public Department HeadOfDepartment { get; set; }

        // قسم له مدرسين كتير
        public ICollection<Instructor> Instructors { get; set; } = new HashSet<Instructor>();

        // قسم له كورسات
        public ICollection<Course> Courses { get; set; } = new HashSet<Course>();
    }
}
