using CustoLaser.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CustoLaser.Infra.Configurations
{
    public class ProductSupplyConfig : IEntityTypeConfiguration<ProductSupply>
    {
        public void Configure(EntityTypeBuilder<ProductSupply> builder)
        {
            builder.ToTable("ProdutoInsumos");

            builder.HasKey(pi => pi.Id);

            builder.Property(pi => pi.Quantidade)
                .HasPrecision(18, 4)
                .IsRequired();

            builder.Property(pi => pi.CustoUnitarioSnapshot)
                .HasPrecision(18, 2)
                .IsRequired();

            //builder.Property(pi => pi.Unidade)
            //    .HasConversion<int>()
            //    .IsRequired();

            builder.Property(pi => pi.DataRegistro)
                .IsRequired();

            // Relacionamentos
            builder.HasOne(pi => pi.Produto)
                .WithMany()
                .HasForeignKey(pi => pi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(pi => pi.Insumo)
                .WithMany()
                .HasForeignKey(pi => pi.SupplyId)
                .OnDelete(DeleteBehavior.Restrict);

            // Índice composto (evita duplicatas)
            builder.HasIndex(pi => new { pi.ProductId, pi.SupplyId });
        }
    }
}

