using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Persistence
{
    public sealed class Category
    {
        public int Id { get; set; }
        public required string Name { get; set; }

        public IList<Book> Books { get; init; } = [];
    }
}
