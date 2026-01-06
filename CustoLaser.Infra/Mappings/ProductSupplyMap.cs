using CustoLaser.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CustoLaser.Infra.Mappings
{
    public class ProductSupplyMap : IEntityTypeConfiguration<ProductSupply>
    {
        public void Configure(EntityTypeBuilder<ProductSupply> builder)
        {
            builder.ToTable("ProdutosInsumos");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Quantidade)
                .HasPrecision(18, 4)
                .IsRequired();

            builder.Property(x => x.CustoUnitarioSnapshot)
                .HasPrecision(18, 4);

            builder.Property(x => x.DataRegistro)
                .HasDefaultValueSql("GETDATE()");

            builder.HasOne(pi => pi.Produto)
                   .WithMany(p => p.Insumos)
                   .HasForeignKey(pi => pi.ProductId);

            builder.HasOne(x => x.Insumo)
                .WithMany(i => i.ProdutoInsumos)
                .HasForeignKey(x => x.SupplyId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Ignore(x => x.CustoTotalSnapshot);

        }
    }
}
