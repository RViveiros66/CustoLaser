using CustoLaser.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CustoLaser.Infra.Configurations
{
    public class SupplyConfig : IEntityTypeConfiguration<Supply>
    {
        public void Configure(EntityTypeBuilder<Supply> builder)
        {
            // Tabela
            builder.ToTable("Insumos");

            // Chave primária
            builder.HasKey(i => i.Id);

            // Propriedades
            builder.Property(i => i.Nome)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(i => i.Tipo)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(50);

            builder.Property(i => i.Unidade)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(50);

            builder.Property(i => i.CustoUnitario)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.Property(i => i.EstoqueReferencia)
                .HasPrecision(18, 3);

            builder.Property(i => i.Observacao)
                .HasMaxLength(500);

            // Índices
            builder.HasIndex(i => i.Nome)
                .IsUnique();

            // Relacionamento com ProdutoInsumo (coleção com backing field)
            builder.HasMany(i => i.ProdutoInsumos)
                .WithOne(pi => pi.Insumo)
                .HasForeignKey(pi => pi.SupplyId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

