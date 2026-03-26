
namespace LibraryApi.Core.Requests
{
    public class UpdateBookRequest
    {
        public required string Name {  get; init; }
        public required decimal Price { get; init; }
        public required string Publisher { get; init; }
        public required string Auther { get; init; }
        public required string Category { get; init; }

    }
}
