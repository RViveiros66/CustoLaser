using CustoLaser.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CustoLaser.Domain.Enums;

namespace CustoLaser.Infra.Mappings
{
    public class ParametroSistemaMap : IEntityTypeConfiguration<ParametroSistema>
    {
        public void Configure(EntityTypeBuilder<ParametroSistema> builder)
        {
            builder.ToTable("ParametrosSistema");

            builder.HasKey(x => x.ParametroSistemaId);

            // Relacionamento com CategoriaParametro
            builder.HasOne(x => x.CategoriaParametro)
                .WithMany(x => x.Parametros)
                .HasForeignKey(x => x.CategoriaParametroId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.Chave)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Nome)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.TipoValor)
                .HasConversion<int>()  // salva como int
                .IsRequired();

            // Campos de valores opcionais
            builder.Property(x => x.ValorDecimal).HasColumnType("decimal(18,4)");
            builder.Property(x => x.ValorInteiro);
            builder.Property(x => x.ValorTexto).HasMaxLength(1000);
            builder.Property(x => x.ValorBooleano);

            builder.Property(x => x.Ativo)
                .HasDefaultValue(true);

            builder.Property(x => x.DataAtualizacao)
                .HasDefaultValueSql("GETDATE()");
        }
    }
}

