using Library.Persistence;
using LibraryApi.Services;
using LibraryApi.Web.Endpoints;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("MyDbContext"));

            });
            builder.Services
                .AddScoped<BookServices>()
                .AddScoped<CategoryService>()
                .AddScoped<MemberService>()
                .AddScoped<BookIssueService>();

            var app = builder.Build();

            app.UseHttpsRedirection();
            RouteGroupBuilder apiGroup =  app.MapGroup("api");



            apiGroup.MapCategoryEndpoints()
                .MapBookEndpoints()
                .MapIssueBookEndpoints()
                .MapMemberEndpoints();


            app.MapGet("/", () => "Hello World!");

            app.Run();
        }
    }
}
