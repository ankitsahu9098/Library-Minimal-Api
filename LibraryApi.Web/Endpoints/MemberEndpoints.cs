using LibraryApi.Core.Dtos;
using LibraryApi.Core.Requests;
using LibraryApi.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace LibraryApi.Web.Endpoints
{
    public static class MemberEndpoints
    {

        public static IEndpointRouteBuilder MapMemberGroup(this IEndpointRouteBuilder endpoints)
        {
            //IEndpointRouteBuilder memberGroup = endpoints.MapMasterGroup();

            return endpoints
                .MapMasterGroup()
                .MapGroup("members");
        }


        public static IEndpointRouteBuilder MapMemberEndpoints(this IEndpointRouteBuilder endpoints)
        {
            ArgumentNullException.ThrowIfNull(endpoints);

            IEndpointRouteBuilder memberGroup = endpoints.MapMemberGroup();

                   
                memberGroup.MapGet("", GetMembers);
            memberGroup.MapPost("", AddMember);
                return endpoints;
        }

        public static Ok<IEnumerable<MemberDto>> GetMembers(MemberService service)
        {
            
            return TypedResults.Ok(service.GetMemberList());
        }

        public static Ok<MemberDto>AddMember(MemberService service, CreaterMemberRequest request)
        {
            MemberDto savedMember = service.CreateMember(request);
            return TypedResults.Ok(savedMember);
        }
    }
}
