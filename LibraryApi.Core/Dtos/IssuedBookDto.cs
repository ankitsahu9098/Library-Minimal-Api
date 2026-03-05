using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryApi.Core.Dtos
{
    public sealed class IssuedBookDto
    {
        public IssuedBookDto(int id, int bookId, int memberId, DateOnly isseDate, DateOnly returnDate)
        {
            Id = id;
            BookId = bookId;
            MemberId = memberId;
            IssueDate = isseDate;
            RetuenDate = returnDate;
        }

        public int Id { get; }
        public int BookId { get; }
        public int MemberId { get; }
        public DateOnly IssueDate { get; }
        public DateOnly RetuenDate { get; }
    }
}
