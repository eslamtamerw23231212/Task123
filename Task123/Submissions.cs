using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task123
{
    public class Submissions
    {
        [Key]
        public int SubmissionId { get; set; }
        public int AssgnmentId { get; set; }
        [ForeignKey(nameof(AssgnmentId))]

        public Assignment assignment { get; set; }
        //
        public int StudentId { get; set; }
        [ForeignKey(nameof(StudentId))]
        public Student student { get; set; }
        //
        public DateTime SubmissionDate { get; set; }
        public decimal Grade { get; set; }
    }
}
