using BuffetRental.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BuffetRental.Data.Configurations
{
    public class ItemConfiguration : IEntityTypeConfiguration<Item>
    {
        public void Configure(EntityTypeBuilder<Item> builder)
        {
            builder.ToTable("item");

            builder.HasKey(i => i.Id);
            builder.Property(i => i.Id).HasColumnName("id");
            builder.Property(i => i.Code).HasColumnName("codigo").HasMaxLength(50).IsRequired();
            builder.Property(i => i.Name).HasColumnName("nome").HasMaxLength(200).IsRequired();
            builder.Property(i => i.Category).HasColumnName("categoria").HasMaxLength(100).IsRequired();
            builder.Property(i => i.TotalStock).HasColumnName("estoque_total").IsRequired();
            builder.Property(i => i.RentedQuantity).HasColumnName("alugado").IsRequired();
            builder.Property(i => i.DailyRate).HasColumnName("valor_diaria").HasPrecision(18, 2).IsRequired();
            builder.Property(i => i.Description).HasColumnName("descricao").HasMaxLength(1000);

            builder.HasIndex(i => i.Code).IsUnique();
        }
    }
}
