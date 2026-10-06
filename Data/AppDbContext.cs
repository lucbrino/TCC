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

        // TODO: Add other DbSet<> properties when the remaining database entities are created.
        // public DbSet<Models.Entities.Item> Items { get; set; }
        // public DbSet<Models.Entities.Quote> Quotes { get; set; }
        // public DbSet<Models.Entities.Invoice> Invoices { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.ToTable("cliente");

                entity.HasKey(cliente => cliente.Id);

                entity.Property(cliente => cliente.Nome)
                    .IsRequired();

                entity.Property(cliente => cliente.Email)
                    .IsRequired();

                entity.Property(cliente => cliente.Celular)
                    .IsRequired();

                entity.Property(cliente => cliente.DataNascimento)
                    .IsRequired();

                entity.Property(cliente => cliente.Cep)
                    .IsRequired();

                entity.Property(cliente => cliente.Logradouro)
                    .IsRequired();

                entity.Property(cliente => cliente.Numero)
                    .IsRequired();

                entity.Property(cliente => cliente.Cidade)
                    .IsRequired();

                entity.Property(cliente => cliente.Estado)
                    .IsRequired();

                // Check constraints matching the database schema
                entity.ToTable(table =>
                {
                    table.HasCheckConstraint("chk_cpf", "cpf IS NULL OR cpf ~ '^[0-9]{11}$'");
                    table.HasCheckConstraint("chk_cnpj", "cnpj IS NULL OR cnpj ~ '^[0-9]{14}$'");
                    table.HasCheckConstraint("chk_documento", "cpf IS NOT NULL OR cnpj IS NOT NULL");
                    table.HasCheckConstraint("chk_documento_exclusivo", "NOT (cpf IS NOT NULL AND cnpj IS NOT NULL)");
                    table.HasCheckConstraint("chk_celular", "celular ~ '^\\+?[0-9]{8,15}$'");
                    table.HasCheckConstraint("chk_email", "email ~ '^[^@]+@[^@]+\\.[^@]+$'");
                });
            });
        }
    }
}
