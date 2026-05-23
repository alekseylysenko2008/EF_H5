using System;
using System.Collections.Generic;
using System.Text;

namespace EF_H4.Models
{
    public class BookIssue
    {
        public int IssueId { get; set; }
        public int BookId { get; set; }
        public string ReaderName { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public Book Book { get; set; }
    }
}
