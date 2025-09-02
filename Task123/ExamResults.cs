using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task123
{
    public class ExamResults
    {
        [Key]
        public int ExamResultId { get; set; }
        //
        public int ExamId { get; set; }
        [ForeignKey(nameof(ExamId))]
        public Exam exam { get; set; }
        //
        public int StudentId { get; set; }
        [ForeignKey(nameof(StudentId))]
        public Student student { get; set; }
        //
        public decimal Score { get; set; }
    }
}
