using Library.Persistence;
using LibraryApi.Core.Dtos;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace LibraryApi.Services
{
    public class BookIssueService
    {
        private readonly AppDbContext _appDbContext;
        private readonly ILogger<BookIssueService> _logger;

        public BookIssueService(AppDbContext dbContext, ILogger<BookIssueService> logger)
        {
            _appDbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            _logger = logger;
        }

        public IEnumerable<BookIssue> GetIssues()
        {
            return _appDbContext.IssueBook
                .Select(book => new IssuedBookDto(book.Id, book.bookId, book.memberId, book.issueDate, book.returnDate);
        }
    }
}
