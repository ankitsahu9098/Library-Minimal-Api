using LibraryApi.Core.Dtos;
using LibraryApi.Core.Requests;
using LibraryApi.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace LibraryApi.Web.Endpoints
{
    public static class CategoryEndpoints
    {
        public static IEndpointRouteBuilder MapCategoryGroup(this IEndpointRouteBuilder endpoints)
        {
            return endpoints
                .MapMasterGroup()
                .MapGroup("categories");
        }
        public static IEndpointRouteBuilder MapCategoryEndpoints(this IEndpointRouteBuilder endpoints)
        {
            ArgumentNullException.ThrowIfNull(endpoints);

            IEndpointRouteBuilder categoryGroup = endpoints.MapCategoryGroup();
         

            categoryGroup.MapGet("", GetCategories);
            categoryGroup.MapPost("", AddCategory);
               

            return endpoints;

        }
        public static Ok<IEnumerable<CategoryDto>> GetCategories(CategoryService service)
        {
            IEnumerable<CategoryDto> list = service.GetCategoryList();
            return TypedResults.Ok(list);
        }

        public static Ok<CategoryDto> AddCategory(CategoryService service, CreateCategoryRequest request)
        {
             CategoryDto? savedCategory = service.CreateCategory(request);
            return TypedResults.Ok(savedCategory);
        }

    }
}
