using LibraryApi.Core.Dtos;
using LibraryApi.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Runtime.CompilerServices;

namespace LibraryApi.Web.Endpoints
{
    public static class BookIssueEndpoints
    {
        public static IEndpointRouteBuilder MapIssueBookEndpoints(this  IEndpointRouteBuilder endpoints)
        {
            ArgumentNullException.ThrowIfNull(endpoints);

            RouteGroupBuilder issueBookGroup = endpoints.MapMasterGroup().MapGroup("issuedbook");
            issueBookGroup.MapGet("", GetIssuedDetails);
            issueBookGroup.MapPost("member/{memberId:int}/book/{bookId:int}", CreateIssuedBook);

            return endpoints;

            
        }

        private static Ok<IEnumerable<IssuedBookDto>> GetIssuedDetails(BookIssueService service)
        {
            return TypedResults.Ok(service.GetIssuedBook());
        }



        /* public static IEndpointRouteBuilder MapIssuedBookGroup(this IEndpointRouteBuilder endpoints
          {
             return endpoints
                 .MapGroup("issued");
         }
         public static IEndpointRouteBuilder MapIssuedBookEndpoints(this IEndpointRouteBuilder endpoints)
         {
             ArgumentNullException.ThrowIfNull(endpoints, nameof(endpoints));
             IEndpointRouteBuilder issuedGroup = endpoints.MapIssueBookEndpoints(),'
                 issuedGroup.MapPost("member/{memberId:int}/book/{bookId:int", CreateIssuedBook);
         }
        private static IResult AddIssuedBook(IssuedBookservice service, int bookid, int userid,
        CreateIssuedBookRequest request)
        {
            BookIssedDto? issuedbook = service.AddIssuedBook(bookid, userid, request);
            return issuedbook is null ? TypedResults.NotFound() : TypedResults.Ok(issuedbook);
        }*/


        private static IResult CreateIssuedBook(BookIssueService service, int memberId, int bookId)
        {
            IssuedBookDto? issuedBook = service.CreateBookIssue(memberId, bookId);
            return issuedBook is null ? TypedResults.NotFound() : TypedResults.Ok(issuedBook);
        }

    }
}
