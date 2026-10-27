using BuffetRental.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BuffetRental.Data.Configurations
{
    public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
    {
        public void Configure(EntityTypeBuilder<Invoice> builder)
        {
            builder.ToTable("faturamento");

            builder.HasKey(i => i.Id);
            builder.Property(i => i.Id).HasColumnName("id");
            builder.Property(i => i.Number).HasColumnName("numero").HasMaxLength(50).IsRequired();
            builder.Property(i => i.QuoteId).HasColumnName("quote_id").IsRequired();
            builder.Property(i => i.TotalAmount).HasColumnName("valor_total").HasPrecision(18, 2).IsRequired();
            builder.Property(i => i.IssuedAt).HasColumnName("data_emissao").IsRequired();
            builder.Property(i => i.DueDate).HasColumnName("data_vencimento").IsRequired();
            builder.Property(i => i.PaidAt).HasColumnName("data_pagamento");
            builder.Property(i => i.Status).HasColumnName("status").HasConversion<int>().IsRequired();
            builder.Property(i => i.Notes).HasColumnName("observacao").HasMaxLength(500);

            builder.HasIndex(i => i.Number).IsUnique();
            builder.HasIndex(i => i.QuoteId).IsUnique();

            builder.HasOne(i => i.Quote)
                   .WithOne(q => q.Invoice)
                   .HasForeignKey<Invoice>(i => i.QuoteId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
