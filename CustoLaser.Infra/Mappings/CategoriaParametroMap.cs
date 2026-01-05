using CustoLaser.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CustoLaser.Infra.Mappings
{
    public class CategoriaParametroMap : IEntityTypeConfiguration<CategoriaParametro>
    {
        public void Configure(EntityTypeBuilder<CategoriaParametro> builder)
        {
            builder.ToTable("CategoriaParametros");

            builder.HasKey(x => x.CategoriaParametroId);

            builder.Property(x => x.Nome)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Descricao)
                .HasMaxLength(500);

            builder.Property(x => x.Ativo)
                .HasDefaultValue(true);

            builder.Property(x => x.DataCadastro)
                .HasDefaultValueSql("GETDATE()");

            // Relacionamento 1:N com ParametroSistema
            builder.HasMany(x => x.Parametros)
                .WithOne(x => x.CategoriaParametro)
                .HasForeignKey(x => x.CategoriaParametroId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

