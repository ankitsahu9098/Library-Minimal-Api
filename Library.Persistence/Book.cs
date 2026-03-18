using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Persistence
{
    public sealed class Book
    {
        public int Id { get; set; }
        public required string Name { get; set; }    
        public decimal Price { get; set; }
        public required string Publisher { get; set; }
        public required string Author { get; set; }
        public int CategoryId { get; set; }

        public Category? Category { get; set; }
      

    }
}
