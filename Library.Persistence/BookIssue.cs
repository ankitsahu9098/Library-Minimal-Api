using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Persistence
{
    public sealed class BookIssue
    {
        public required int Id { get; set; }
        public required int BookId { get; set; }
        public required int MemberId { get; set; }
        public DateOnly IssueDate { get; set; }
        public DateOnly? ReturnDate { get; set; }
        public DateOnly? RenewDate { get; set; }

        public required Member Member { get; set; }
        public required Book Book { get; set; }

    }
       
}
