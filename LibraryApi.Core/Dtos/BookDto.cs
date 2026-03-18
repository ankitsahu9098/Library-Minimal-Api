using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryApi.Core.Dtos
{
    public sealed class BookDto
    {
        public BookDto(int id, string name, string publisher, string author,string category) {
            Id = id;
            Name = name;
            Publisher = publisher;
            Author = author;
            Category = category;

        }
        public int Id { get; init;  }
        public string Name { get; }
        public string Publisher { get; }
        public string Author { get; }
        public string Category { get; }
    }
}
    