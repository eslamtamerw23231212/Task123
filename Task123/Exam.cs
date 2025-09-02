using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task123
{
    public class Exam
    {
        public int ExamId { get; set; }
        //
        public int CourseId { get; set; }
        [ForeignKey(nameof(CourseId))]
        public Course course { get; set; }
        //
        [Required]
        public DateTime ExamDate { get; set; }
        //
        [Required]
        public string Type { get; set; }
        //
        public ExamResults examResults { get; set; }
    }
}
