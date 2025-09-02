using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task123
{
    
    public class BookLoans
    {
        [Key]
        public int LoanId { get; set; }
        public int BookId { get; set; }
        [ForeignKey(nameof(BookId))]

        public Books Books { get; set; }
        public int StudentId { get; set; }
        [ForeignKey(nameof(StudentId))]
        public Student Student { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime ReturnDate { get; set; }
        //
        //public int BookId1 { get; set; }
        //[ForeignKey(nameof(BookId1))]
        //public Books books { get; set; }
    }
}
