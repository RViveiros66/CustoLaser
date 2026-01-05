using CustoLaser.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CustoLaser.Infra.Configurations
{
    public class CategoriaParametroConfig : IEntityTypeConfiguration<CategoriaParametro>
    {
        public void Configure(EntityTypeBuilder<CategoriaParametro> builder)
        {
            builder.HasKey(c => c.CategoriaParametroId);

            builder.Property(c => c.Nome)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Descricao)
                .HasMaxLength(250);
        }
    }
}


