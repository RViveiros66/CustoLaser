using CustoLaser.Domain.Entities;
using CustoLaser.Domain.Models;
using CustoLaser.Infra.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CustoLaser.Infra.Context
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // DbSets
        public DbSet<Produto> Produtos { get; set; } = default!;
        public DbSet<Insumo> Insumos { get; set; } = default!;
        public DbSet<ProdutoInsumo> ProdutoInsumos { get; set; } = default!;
        public DbSet<Configuracao> Configuracoes { get; set; } = default!;
        public DbSet<CategoriaParametro> CategoriaParametros { get; set; } = default!;
        public DbSet<ParametroSistema> ParametrosSistema { get; set; } = default!;
        public DbSet<Maquina> Maquinas { get; set; } = default!;
        public DbSet<Orcamento> Orcamentos { get; set; } = default!;
        public DbSet<OrcamentoItem> OrcamentoItens { get; set; } = default!;


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Aplica as configurações de mapeamento via Fluent API (ex: Map.cs, Config.cs)
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

            // Mapeamento específico de Maquina
            modelBuilder.Entity<Maquina>(entity =>
            {
                entity.ToTable("Maquinas");

                entity.Property(m => m.Nome)
                      .HasMaxLength(100)
                      .IsRequired();

                entity.Property(m => m.CustoHora)
                      .HasPrecision(10, 2)
                      .IsRequired();

                entity.Property(m => m.Descricao)
                      .HasMaxLength(255);
            });

            // Mapeamento adicional para Produto (precisão do campo financeiro)
            modelBuilder.Entity<Produto>(entity =>
            {
                entity.Property(p => p.UltimoPrecoVenda)
                      .HasPrecision(10, 2);
            });

            // =======================
            // Orcamento
            // =======================
            modelBuilder.Entity<Orcamento>(entity =>
            {
                entity.ToTable("Orcamentos");

                entity.HasKey(o => o.Id);

                entity.Property(o => o.ProdutoNome)
                      .HasMaxLength(200)
                      .IsRequired();

                entity.HasMany(o => o.Itens)
                      .WithOne(i => i.Orcamento)
                      .HasForeignKey(i => i.OrcamentoId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // =======================
            // OrcamentoItem
            // =======================
            modelBuilder.Entity<OrcamentoItem>(entity =>
            {
                entity.ToTable("OrcamentoItens");

                entity.HasKey(i => i.Id);

                entity.Property(i => i.Quantidade)
                      .HasPrecision(10, 2)
                      .IsRequired();

                entity.Property(i => i.CustoUnitario)
                      .HasPrecision(10, 2)
                      .IsRequired();

                entity.Property(i => i.PrecoUnitario)
                      .HasPrecision(10, 2)
                      .IsRequired();

            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
