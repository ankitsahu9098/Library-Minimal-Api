using Library.Persistence;
using LibraryApi.Services;
using LibraryApi.Web.Endpoints;
using Microsoft.EntityFrameworkCore;
using Microsoft.Net.Http.Headers;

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

            //builder.Services.AddCors()
            builder.Services.AddCors(option =>
            {
                option.AddDefaultPolicy(policyBuilder =>
                {
                    policyBuilder
                    .WithOrigins("https://localhost:5173")
                    .AllowAnyMethod()
                    .AllowCredentials()
                    .WithHeaders(HeaderNames.ContentType, HeaderNames.ContentLength, HeaderNames.ContentEncoding, HeaderNames.AccessControlAllowOrigin);
                });
            });
            var app = builder.Build();

            app.UseCors(option =>
            {
                option.AllowAnyHeader();
                option.AllowAnyMethod();
                option.AllowAnyOrigin();
            });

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
