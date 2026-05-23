using System;
using System.Collections.Generic;
using System.Text;

namespace EF_H4.Models
{
    public class Book
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
        public bool Available { get; set; }
        public List<BookIssue> BookIssues { get; set; }
    }
}
