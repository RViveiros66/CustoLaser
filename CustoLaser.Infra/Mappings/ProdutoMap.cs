using CustoLaser.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CustoLaser.Infra.Mappings
{
    public class ProdutoMap : IEntityTypeConfiguration<Produto>
    {
        public void Configure(EntityTypeBuilder<Produto> builder)
        {
            builder.ToTable("Produtos");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Nome)
                .IsRequired()
                .HasMaxLength(120);

            builder.Property(x => x.Descricao)
                .HasMaxLength(500);

            builder.Property(x => x.AlturaMm)
                .IsRequired();

            builder.Property(x => x.LarguraMm)
                .IsRequired();

            builder.Property(x => x.TempoCortePadraoMinutos)
                .HasPrecision(10, 2);

            builder.Property(x => x.DataCadastro)
                .IsRequired()
                .HasColumnType("datetime2");

            builder.Property(x => x.DataAtualizacao)
                .HasColumnType("datetime2");


            // Relacionamento (campo backing field privado)
            builder.HasMany(x => x.Insumos)
                .WithOne(pi => pi.Produto)
                .HasForeignKey(pi => pi.ProdutoId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Metadata
                .FindNavigation(nameof(Produto.Insumos))!
                .SetPropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}



