using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Persistence
{
    public sealed class BookIssue
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public int MemberId { get; set; }
        public DateOnly IssueDate { get; set; }
        public DateOnly ReturnDate { get; set; }

    }
       
}
