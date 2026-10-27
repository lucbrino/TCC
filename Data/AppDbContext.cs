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
        public DbSet<Quote> Quotes { get; set; } = null!;
        public DbSet<QuoteItem> QuoteItems { get; set; } = null!;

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

            modelBuilder.Entity<Quote>(entity =>
            {
                entity.ToTable("orcamento");

                entity.HasKey(q => q.Id);
                entity.Property(q => q.Id).HasColumnName("id");
                entity.Property(q => q.Numero).HasColumnName("numero").HasMaxLength(50).IsRequired();
                entity.Property(q => q.ClienteId).HasColumnName("cliente_id").IsRequired();
                entity.Property(q => q.Evento).HasColumnName("evento").HasMaxLength(200);
                entity.Property(q => q.DataInicio).HasColumnName("data_inicio").IsRequired();
                entity.Property(q => q.DataFim).HasColumnName("data_fim").IsRequired();
                entity.Property(q => q.Dias).HasColumnName("dias").IsRequired();
                entity.Property(q => q.Frete).HasColumnName("frete").HasPrecision(18, 2).HasDefaultValue(0);
                entity.Property(q => q.Desconto).HasColumnName("desconto").HasPrecision(18, 2).HasDefaultValue(0);
                entity.Property(q => q.ValorTotal).HasColumnName("valor_total").HasPrecision(18, 2).IsRequired();
                entity.Property(q => q.Status).HasColumnName("status").HasConversion<int>().IsRequired();
                entity.Property(q => q.CreatedAt).HasColumnName("created_at");

                entity.HasIndex(q => q.Numero).IsUnique();

                entity.HasOne(q => q.Cliente)
                      .WithMany()
                      .HasForeignKey(q => q.ClienteId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(q => q.Itens)
                      .WithOne(qi => qi.Quote)
                      .HasForeignKey(qi => qi.QuoteId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<QuoteItem>(entity =>
            {
                entity.ToTable("item_orcamento");

                entity.HasKey(qi => qi.Id);
                entity.Property(qi => qi.Id).HasColumnName("id");
                entity.Property(qi => qi.QuoteId).HasColumnName("quote_id").IsRequired();
                entity.Property(qi => qi.ItemId).HasColumnName("item_id").IsRequired();
                entity.Property(qi => qi.Quantidade).HasColumnName("quantidade").IsRequired();
                entity.Property(qi => qi.ValorDiaria).HasColumnName("valor_diaria").HasPrecision(18, 2).IsRequired();
                entity.Property(qi => qi.Subtotal).HasColumnName("subtotal").HasPrecision(18, 2).IsRequired();

                entity.HasOne(qi => qi.Item)
                      .WithMany()
                      .HasForeignKey(qi => qi.ItemId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
