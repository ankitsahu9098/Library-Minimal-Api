using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Persistence.Configurations
{
    public sealed class IssueBookEntityConfiguration : IEntityTypeConfiguration<BookIssue>
    {
        public void Configure(EntityTypeBuilder<BookIssue> builder)
        {
           
            builder.HasKey(x => x.Id);
  

        }
    }
}
