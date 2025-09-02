using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task123
{
    public class Libraries
    {
        [Key]
        public int LibraryId { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        //
        public Books Books { get; set; }
        //
        public ICollection<LibraryBook> libraryBooks { get; set; } = new HashSet<LibraryBook>();
    }
}
