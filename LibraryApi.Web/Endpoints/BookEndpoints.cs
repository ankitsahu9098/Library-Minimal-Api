using LibraryApi.Core.Dtos;
using LibraryApi.Core.Requests;
using LibraryApi.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace LibraryApi.Web.Endpoints
{
    public static class BookEndpoints
    {
        public static IEndpointRouteBuilder MapBookEndpoints(this IEndpointRouteBuilder endpoints)
        {
            ArgumentNullException.ThrowIfNull(endpoints); 
               
            RouteGroupBuilder bookGroup = endpoints.MapMasterGroup().MapGroup("books");
            IEndpointRouteBuilder categoryGroup = endpoints.MapCategoryGroup();           

            bookGroup.MapGet("", GetAllBooks);
            categoryGroup.MapGet("{id:int}/books", GetllByCategory);
            bookGroup.MapPost("", AddBook);

            return endpoints;
        }

        private static Ok<IEnumerable<BookDto>> GetAllBooks(BookServices services)
        {
            return TypedResults.Ok(services.GetBooksList());
        }
        private static Ok<IEnumerable<BookDto>>GetllByCategory(BookServices services, int id)
        {
            return TypedResults.Ok(services.GetBooksByCategory(id));
        }
        private static Ok<BookDto> AddBook(BookServices services, CreateBookRequest request)
        {
            return TypedResults.Ok(services.CreateBook(request));
        }
    }
}
