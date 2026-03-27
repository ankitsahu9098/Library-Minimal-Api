
namespace LibraryApi.Core.Requests
{
    public class UpdateBookRequest
    {
        public required string Name {  get; init; }
        public required decimal Price { get; init; }
        public required string Publisher { get; init; }
        public required string Author { get; init; }
        public required int CategoryId { get; init; }

    }
}
