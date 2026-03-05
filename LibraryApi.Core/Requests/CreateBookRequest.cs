using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryApi.Core.Requests
{
    public class CreateBookRequest
    {
        [Key] public int Id { get; set; }
        
        [Required] public required string Name { get; set; }

         public decimal Price { get; set; }
        
        [Required] public required string Publisher { get; set; }

        [Required] public required string Author { get; set; }
        public int CategoryId { get; set; }

    }
}
