using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryApi.Core.Dtos
{
    public sealed class IssuedBookDto
    {
        public IssuedBookDto(int id, string name, string type, string bookName, DateOnly isseDate, DateOnly? returnDate, DateOnly? renewDate)
        {
            Id = id;
            MemberName = name;
            MemberType = type;
            BookName = bookName;
            IssueDate = isseDate;
            ReturnDate = returnDate;
            RenewDate = renewDate;
        }

        public int Id { get; }
        public string MemberName { get; }
        public string MemberType { get; }
        public string BookName { get; }
        public DateOnly IssueDate { get; }
        public DateOnly? ReturnDate { get; }

        public DateOnly? RenewDate { get; set; }

    }
}
