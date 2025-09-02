using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task123
{
    [PrimaryKey(nameof(LibraryId),nameof(BookId))]
    public class LibraryBook
    {
        public int LibraryId { get; set; }
        [ForeignKey(nameof(LibraryId))]
        public Libraries libraries { get; set; }
        //
        public int BookId { get; set; }
        [ForeignKey(nameof(BookId))]

        public Books books { get; set; }
    }
}
