using System;


namespace LibraryApi.Core.Dtos
{
    public class CategoryWithBookDto(int id, string name, IReadOnlyList<BookDto> Books)
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public IReadOnlyList<BookDto> Books { get; set; } = Books ?? throw new ArgumentNullException(nameof(Books));
    }
}
