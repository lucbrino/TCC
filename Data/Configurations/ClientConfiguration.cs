using BuffetRental.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BuffetRental.Data.Configurations
{
    public class ClientConfiguration : IEntityTypeConfiguration<Client>
    {
        public void Configure(EntityTypeBuilder<Client> builder)
        {
            builder.ToTable("cliente");

            builder.HasKey(c => c.Id);
            builder.Property(c => c.Id).HasColumnName("id");
            builder.Property(c => c.Name).HasColumnName("nome").HasMaxLength(200).IsRequired();
            builder.Property(c => c.Phone).HasColumnName("celular").HasMaxLength(20).IsRequired();
            builder.Property(c => c.Email).HasColumnName("email").HasMaxLength(254).IsRequired();
            builder.Property(c => c.Cpf).HasColumnName("cpf").HasMaxLength(14);
            builder.Property(c => c.Cnpj).HasColumnName("cnpj").HasMaxLength(18);
            builder.Property(c => c.BirthDate).HasColumnName("data_nascimento");
            builder.Property(c => c.Notes).HasColumnName("observacao").HasMaxLength(500);
            builder.Property(c => c.Address).HasColumnName("endereco_cliente").HasMaxLength(500);
        }
    }
}
