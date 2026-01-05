//using CustoLaser.Domain.Models;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Metadata.Builders;

//namespace CustoLaser.Infra.Mappings
//{
//    public class InsumoMap : IEntityTypeConfiguration<Insumo>
//    {
//        public void Configure(EntityTypeBuilder<Insumo> builder)
//        {
//            builder.ToTable("Insumos");

//            builder.HasKey(i => i.Id);

//            builder.Property(i => i.Id)
//                .HasColumnName("InsumoId")
//                .ValueGeneratedOnAdd();

//            builder.Property(i => i.Nome)
//                .IsRequired()
//                .HasMaxLength(100)
//                .HasColumnType("varchar(100)");

//            builder.Property(i => i.Tipo)
//                .IsRequired()
//                .HasConversion<int>()
//                .HasColumnName("TipoInsumo");

//            builder.Property(i => i.Unidade)
//                .IsRequired()
//                .HasConversion<int>()
//                .HasColumnName("UnidadeMedida");

//            builder.Property(i => i.PrecoUnitario)
//                .IsRequired()
//                .HasColumnType("decimal(18,4)");

//            builder.Property(i => i.EstoqueReferencia)
//                .HasColumnType("decimal(18,4)");

//            builder.Property(i => i.Observacao)
//                .HasMaxLength(500)
//                .HasColumnType("varchar(500)");

//            builder.Property(i => i.DataCadastro)
//                .IsRequired()
//                .HasColumnType("datetime2");

//            builder.Property(i => i.DataAtualizacao)
//                .HasColumnType("datetime2");

//            // Navegação com backing field - CORREÇÃO
//            builder
//                .HasMany(i => i.ProdutoInsumos)
//                .WithOne(pi => pi.Insumo)
//                .HasForeignKey(pi => pi.InsumoId)
//                .OnDelete(DeleteBehavior.Restrict);

//            // Configurar o backing field explicitamente
//            builder
//                .Metadata
//                .FindNavigation(nameof(Insumo.ProdutoInsumos))!
//                .SetPropertyAccessMode(PropertyAccessMode.Field);

//        }
//    }
//}


