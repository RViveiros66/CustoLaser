using CustoLaser.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CustoLaser.Infra.Configurations
{
    public class ParametroSistemaConfig : IEntityTypeConfiguration<ParametroSistema>
    {
        public void Configure(EntityTypeBuilder<ParametroSistema> builder)
        {
            builder.HasKey(p => p.ParametroSistemaId);

            builder.Property(p => p.Chave)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.Nome)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(p => p.TipoValor)
                .IsRequired();

            builder.Property(p => p.Ativo)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(p => p.DataAtualizacao)
                .IsRequired();

            // Relacionamento com CategoriaParametro
            builder.HasOne(p => p.CategoriaParametro)
                .WithMany(c => c.Parametros)
                .HasForeignKey(p => p.CategoriaParametroId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

