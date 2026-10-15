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
        }
    }
}
