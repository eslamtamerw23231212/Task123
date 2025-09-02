using System.Collections.Generic;

namespace Task123
{
    public class Classroom
    {
        public int ClassroomId { get; set; }
        public string Building { get; set; }
        public int RoomNumber { get; set; }
        public int Capacity { get; set; }

        public ICollection<CourseSchedule> CourseSchedules { get; set; }
    }
}
