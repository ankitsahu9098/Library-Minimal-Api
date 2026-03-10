using Library.Persistence;
using LibraryApi.Core.Dtos;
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
            IQueryable<BookIssue> query =  _appDbContext.BookIssue.AsQueryable();

            if(memberId != null)
            {
                query = query.Where(m => m.Member.Id.Equals(memberId));
            }
            if(bookId != null)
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
     
        //public IEnumerable<IssuedBookDto> GetIssuedBook()
        //{
        //    return _appDbContext.BookIssue
        //        .Select(i => new IssuedBookDto(
        //            i.Id,
        //            i.Member.Name,
        //            i.Member.MemberType,
        //            i.Book.Name,
        //            i.IssueDate,
        //            i.ReturnDate)).ToList();
           
        //}
    }
}
