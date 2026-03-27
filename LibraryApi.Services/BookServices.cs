using Library.Persistence;
using LibraryApi.Core.Dtos;
using LibraryApi.Core.Requests;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq;

namespace LibraryApi.Services
{
    public sealed class BookServices
    {
        private readonly AppDbContext _dbContext;
        private readonly ILogger<BookServices> _logger;

        public BookServices(AppDbContext dbContext, ILogger<BookServices> logger)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            _logger = logger;
        }

        public IEnumerable<BookDto> GetBooksList()
        {
            return _dbContext.Book
                .Select(book => new BookDto(book.Id, book.Name, book.Publisher, book.Author, book.Category.Name))
                .ToList();
        }


        public IEnumerable<BookDto> GetBooksByCategory(int categoryId)
        {
            return _dbContext.Book
                .Where(book => book.CategoryId == categoryId)
                .Select(book => new BookDto(
                        book.Id,
                        book.Name,
                        book.Publisher,
                        book.Author,
                        book.Category.Name

                        ))
                .ToList();

        }
        public BookDto? CreateBook(CreateBookRequest request)
        {
            try
            {
                Book? book = _dbContext.Book.FirstOrDefault(s => s.Name == request.Name);
                if (book is not null)
                {
                    throw new ConflictException($"Book with Name {request.Name} is already exist");
                }
                book = new Book { Name = request.Name, Price = request.Price, Publisher = request.Publisher, Author = request.Author, CategoryId = request.CategoryId };
                _dbContext.Book.Add(book);
                _dbContext.SaveChanges();
                return new BookDto(book.Id, book.Name, book.Publisher, book.Author, book.Category.Name);
            }
            catch (ConflictException ex)
            {
                _logger.LogError(ex, $"Error while creating book with Name {request.Name} some conflict accured!");
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, $"Error while creating book with Name {request.Name} problem in execution in sql query!");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error while creating book with Name {request.Name}");
            }
            return null;
        }
        public BookDto? UpdateBook(int id, UpdateBookRequest request)
        {

            Book? book = _dbContext.Book.Find(id);
            if (book is null)
            {
                throw new KeyNotFoundException($"Book with id {id} not found");
            }
            if (request is null)
            {
                throw new ArgumentNullException(nameof(request));
            }
            Category? category = _dbContext.Category.Find(request.CategoryId);
            book.Name = request.Name;
            book.Price = request.Price;
            book.Publisher = request.Publisher;
            book.Author = request.Author;
            book.CategoryId = request.CategoryId;

            _dbContext.SaveChanges();

            return new BookDto(book.Id, book.Name, book.Publisher, book.Author, category.Name);


        }
        public void DeleteBook(int id)
        {
            Book? book = _dbContext.Book.Find(id);
            if (book is null)
            {
                throw new KeyNotFoundException($"Book with id {id} not found");
            }
            _dbContext.Book.Remove(book);
            _dbContext.SaveChanges();
        }
    }
}

