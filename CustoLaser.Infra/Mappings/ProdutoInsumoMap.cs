using CustoLaser.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CustoLaser.Infra.Mappings
{
    public class ProdutoInsumoMap : IEntityTypeConfiguration<ProdutoInsumo>
    {
        public void Configure(EntityTypeBuilder<ProdutoInsumo> builder)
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
                   .HasForeignKey(pi => pi.ProdutoId);

            builder.HasOne(x => x.Insumo)
                .WithMany(i => i.ProdutoInsumos)
                .HasForeignKey(x => x.InsumoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Ignore(x => x.CustoTotalSnapshot);

        }
    }
}
