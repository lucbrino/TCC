using BuffetRental.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BuffetRental.Data.Configurations
{
    public class QuoteItemConfiguration : IEntityTypeConfiguration<QuoteItem>
    {
        public void Configure(EntityTypeBuilder<QuoteItem> builder)
        {
            builder.ToTable("item_orcamento");

            builder.HasKey(qi => qi.Id);
            builder.Property(qi => qi.Id).HasColumnName("id");
            builder.Property(qi => qi.QuoteId).HasColumnName("quote_id").IsRequired();
            builder.Property(qi => qi.ItemId).HasColumnName("item_id").IsRequired();
            builder.Property(qi => qi.Quantity).HasColumnName("quantidade").IsRequired();
            builder.Property(qi => qi.DailyRate).HasColumnName("valor_diaria").HasPrecision(18, 2).IsRequired();
            builder.Property(qi => qi.Subtotal).HasColumnName("subtotal").HasPrecision(18, 2).IsRequired();

            builder.HasOne(qi => qi.Item)
                   .WithMany()
                   .HasForeignKey(qi => qi.ItemId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
