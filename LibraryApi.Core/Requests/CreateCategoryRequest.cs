using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryApi.Core.Requests
{
    public sealed class CreateCategoryRequest
    {
        [Required]
        public required string Name { get; set; }
    }
}
