using BuffetRental.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BuffetRental.Data.Configurations
{
    public class QuoteConfiguration : IEntityTypeConfiguration<Quote>
    {
        public void Configure(EntityTypeBuilder<Quote> builder)
        {
            builder.ToTable("orcamento");

            builder.HasKey(q => q.Id);
            builder.Property(q => q.Id).HasColumnName("id");
            builder.Property(q => q.Number).HasColumnName("numero").HasMaxLength(50).IsRequired();
            builder.Property(q => q.ClientId).HasColumnName("cliente_id").IsRequired();
            builder.Property(q => q.EventName).HasColumnName("evento").HasMaxLength(200);
            builder.Property(q => q.StartDate).HasColumnName("data_inicio").IsRequired();
            builder.Property(q => q.EndDate).HasColumnName("data_fim").IsRequired();
            builder.Property(q => q.Days).HasColumnName("dias").IsRequired();
            builder.Property(q => q.Freight).HasColumnName("frete").HasPrecision(18, 2);
            builder.Property(q => q.Discount).HasColumnName("desconto").HasPrecision(18, 2);
            builder.Property(q => q.TotalAmount).HasColumnName("valor_total").HasPrecision(18, 2).IsRequired();
            builder.Property(q => q.Status).HasColumnName("status").HasConversion<int>().IsRequired();
            builder.Property(q => q.CreatedAt).HasColumnName("created_at");

            builder.HasIndex(q => q.Number).IsUnique();

            builder.HasOne(q => q.Client)
                   .WithMany()
                   .HasForeignKey(q => q.ClientId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(q => q.Items)
                   .WithOne(qi => qi.Quote)
                   .HasForeignKey(qi => qi.QuoteId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
