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
            return endpoints;

            
        }

        private static Ok<IEnumerable<IssuedBookDto>> GetIssuedDetails(BookIssueService service)
        {
            return TypedResults.Ok(service.GetIssuedBook());
        }

    }
}
