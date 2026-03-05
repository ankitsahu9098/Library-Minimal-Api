using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Library.Persistence.Configurations
{
    public sealed class CategoryEntityConfiguration : IEntityTypeConfiguration<Category>
    {                                                                                                                                           

        public void Configure(EntityTypeBuilder<Category> builder)
        {
           builder.HasKey(c => c.Id);

            builder.Property(c => c.Name)
            .HasMaxLength(100)
            .IsRequired();

            builder
                 .HasMany(category => category.Books)
                 .WithOne(book => book.Category)
                 .HasForeignKey(book => book.CategoryId);

        }
    }
}
