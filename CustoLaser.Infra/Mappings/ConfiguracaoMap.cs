using CustoLaser.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CustoLaser.Infra.Mappings
{
    public class ConfiguracaoMap : IEntityTypeConfiguration<Configuracao>
    {
        public void Configure(EntityTypeBuilder<Configuracao> builder)
        {
            builder.ToTable("Configuracoes");

            builder.HasKey(c => c.ConfiguracaoId);

            builder.Property(c => c.Nome)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Tipo)
                .IsRequired();

            builder.Property(c => c.ValorDecimal)
                   .HasPrecision(18, 4); // ou 18, 6 se quiser mais casas

            builder.Property(c => c.ValorTexto)
                .HasMaxLength(200);

            builder.Property(c => c.DataCadastro)
                .IsRequired();
        }
    }
}
