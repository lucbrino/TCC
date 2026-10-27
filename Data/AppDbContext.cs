using BuffetRental.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BuffetRental.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; } = null!;
        public DbSet<Item> Itens { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.ToTable("cliente");

                entity.HasKey(c => c.Id);
                entity.Property(c => c.Id).HasColumnName("id");
                entity.Property(c => c.Nome).HasColumnName("nome").IsRequired();
                entity.Property(c => c.Celular).HasColumnName("celular").IsRequired();
                entity.Property(c => c.Email).HasColumnName("email").IsRequired();
                entity.Property(c => c.Cpf).HasColumnName("cpf");
                entity.Property(c => c.DataNascimento).HasColumnName("data_nascimento");
                entity.Property(c => c.Observacao).HasColumnName("observacao");
                entity.Property(c => c.Cnpj).HasColumnName("cnpj");
                entity.Property(c => c.EnderecoCliente).HasColumnName("endereco_cliente");
            });

            modelBuilder.Entity<Item>(entity =>
            {
                entity.ToTable("item");

                entity.HasKey(i => i.Id);
                entity.Property(i => i.Id).HasColumnName("id");
                entity.Property(i => i.Codigo).HasColumnName("codigo").HasMaxLength(50).IsRequired();
                entity.Property(i => i.Nome).HasColumnName("nome").HasMaxLength(200).IsRequired();
                entity.Property(i => i.Categoria).HasColumnName("categoria").HasMaxLength(100).IsRequired();
                entity.Property(i => i.EstoqueTotal).HasColumnName("estoque_total").IsRequired();
                entity.Property(i => i.Alugado).HasColumnName("alugado").HasDefaultValue(0);
                entity.Property(i => i.ValorDiaria).HasColumnName("valor_diaria").HasPrecision(18, 2).IsRequired();
                entity.Property(i => i.Descricao).HasColumnName("descricao").HasMaxLength(1000);

                entity.HasIndex(i => i.Codigo).IsUnique();
            });
        }
    }
}
