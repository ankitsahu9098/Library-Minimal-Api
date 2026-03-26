using Library.Persistence;
using LibraryApi.Core.Dtos;
using LibraryApi.Core.Requests;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using static System.Reflection.Metadata.BlobBuilder;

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


        public IEnumerable<IssuedBookDto> GetIssuedBook(int? memberId = null, int? bookId = null)
        {
            IQueryable<BookIssue> query = _appDbContext.BookIssue.AsQueryable();

            if (memberId != null)
            {
                query = query.Where(m => m.Member.Id.Equals(memberId));
            }
            if (bookId != null)
            {
                query = query.Where(b => b.Book.Id.Equals(bookId));
            }
            IList<IssuedBookDto> books = query
                                            .Include(m => m.Member)
                                            .Include(b => b.Book)
                                            .Select(i => new IssuedBookDto(
                                                i.Id,
                                                i.Member.Name,
                                                i.Member.MemberType,
                                                i.Book.Name,
                                                i.IssueDate,
                                                i.ReturnDate,
                                                i.RenewDate
                                                )).ToList();
            return new ReadOnlyCollection<IssuedBookDto>(books);
        }

        public IssuedBookDto CreateBookIssue(int memberId, int bookId)
        {
            Book? book = _appDbContext.Book.FirstOrDefault(b => b.Id == bookId);
            if (book == null)
            {
                // return null;
               throw new KeyNotFoundException(nameof(book));
            }
                                    
            Member? member = _appDbContext.Member.FirstOrDefault(i => i.Id == memberId);
            if (member == null)
            {
                throw new KeyNotFoundException(nameof(member));
                //return null;
            }
       
            BookIssue? issuedBook = _appDbContext.BookIssue.FirstOrDefault(b => b.BookId == bookId &&  b.MemberId == memberId);
            if(issuedBook is not null)
            {
                throw new ConflictException("book alredy issed");
            }
            int issueCount = _appDbContext.BookIssue
                                      .Where(m => m.MemberId == memberId)
                                      .Count();
            if (member.MemberType == "Standard" && issueCount >= 2)
            {
                throw new ConflictException("Standard member cannot issue more than 2 books.");
            }

            issuedBook = new BookIssue
            {
                BookId = bookId,
                MemberId = memberId,
                IssueDate = DateOnly.FromDateTime(DateTime.Today),
                ReturnDate = DateOnly.FromDateTime(DateTime.Today).AddDays(15),

            };
            _appDbContext.Add(issuedBook);
            _appDbContext.SaveChanges();

            return new IssuedBookDto(
                issuedBook.Id,
                member.Name,
                member.MemberType,
                book.Name,
                issuedBook.IssueDate,
                issuedBook.ReturnDate,
                issuedBook.RenewDate
                );

        }
    }
}
