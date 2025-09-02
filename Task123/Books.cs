using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task123
{
    public class Books
    {
        [Key]
        public int BookId { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public int LibraryId { get; set; }
        [ForeignKey(nameof(LibraryId))]
        public Libraries libraries { get; set; }
        //
        public ICollection<LibraryBook> libraryBooks { get; set; } = new HashSet<LibraryBook>();
        //
        //public BookLoans bookLoans { get; set; }
        //
        public int StudentId { get; set; }
        [ForeignKey(nameof(StudentId))]
        public Student Student { get; set; }
        //
        public ICollection<BookLoans> bookLoans2 { get; set; } = new HashSet<BookLoans>();
    }
}
