using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Persistence.Configurations
{
    internal class BookEntityConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.HasKey(b => b.Id);
            builder
                .Property(b => b.Name)
                .IsRequired()
                .HasMaxLength(100);
            builder
                .Property(b => b.Publisher)
                .IsRequired()
                .HasMaxLength(100);
            builder
                .Property(b => b.Author)
                .IsRequired()
                .HasMaxLength(100);
            builder
                .HasOne(book => book.Category)
                .WithMany(Category => Category.Books)
                .HasForeignKey(book => book.CategoryId);

        
        }
    }
}
