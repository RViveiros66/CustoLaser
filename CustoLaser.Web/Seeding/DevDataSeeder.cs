using CustoLaser.Application.DTOs.Supplies;
using CustoLaser.Application.DTOs.ProductSupplies;
using CustoLaser.Application.DTOs.Products;
using CustoLaser.Application.Interfaces;
using CustoLaser.Domain.Common;
using CustoLaser.Domain.Enums;
using CustoLaser.Domain.Models;
using CustoLaser.Infra.Context;
using CustoLaser.Infra.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace CustoLaser.Web.Seeding;

public static class DevDataSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var insumoService = scope.ServiceProvider.GetRequiredService<ISuppplyService>();
        var produtoService = scope.ServiceProvider.GetRequiredService<IProductService>();
        var produtoInsumoService = scope.ServiceProvider.GetRequiredService<IProductSupplyService>();

        // =========================================================
        // 0) ADMIN (IDENTITY)
        // =========================================================
        await EnsureAdminAsync(scope);

        // =========================================================
        // 1) CATEGORIA "Custos" (DbContext direto)
        // =========================================================
        var categoriaCustos = await db.CategoriaParametros
            .FirstOrDefaultAsync(c => c.Nome == "Custos");

        if (categoriaCustos is null)
        {
            categoriaCustos = new CategoryParameter { Nome = "Custos" };
            db.CategoriaParametros.Add(categoriaCustos);
            await db.SaveChangesAsync();
        }

        // =========================================================
        // 2) PARÂMETROS DO SISTEMA (Decimal)
        // =========================================================
        await EnsureDecimalParametro(
            db,
            categoriaCustos.Id,
            ParametroChaves.CustoMaquinaHora,
            "Custo da máquina por hora",
            60m);

        await EnsureDecimalParametro(
            db,
            categoriaCustos.Id,
            ParametroChaves.CustoMaoObraHora,
            "Custo da mão de obra por hora",
            25m);

        // =========================================================
        // 3) INSUMOS
        // =========================================================
        var insumoMdfId = await EnsureInsumo(insumoService, db,
            "MDF 3mm (chapa)", UnidadeMedida.Chapa, 18.50m);

        var insumoColaId = await EnsureInsumo(insumoService, db,
            "Cola (ml)", UnidadeMedida.Mililitro, 0.02m);

        var insumoEmbalagemId = await EnsureInsumo(insumoService, db,
            "Embalagem (un)", UnidadeMedida.Unidade, 0.80m);

        // =========================================================
        // 4) MÁQUINA
        // =========================================================
        var maquina = await db.Maquinas.FirstOrDefaultAsync();
        if (maquina is null)
        {
            maquina = new Machine
            {
                Nome = "Máquina padrão (seed)"
            };
            db.Maquinas.Add(maquina);
            await db.SaveChangesAsync();
        }

        // =========================================================
        // 5) PRODUTO
        // =========================================================
        var produto = await db.Produtos.FirstOrDefaultAsync(p =>
            p.Nome == "Placa decorativa (seed)");

        if (produto is null)
        {
            await produtoService.CreateAsync(new CreateProductDto
            {
                Nome = "Placa decorativa (seed)",
                Description = "Produto seed dev",
                AlturaMm = 100,
                LarguraMm = 80,
                TempoCortePadraoMinutos = 12,
                MaquinaId = maquina.Id
            });

            produto = await db.Produtos
                .AsNoTracking()
                .FirstAsync(p => p.Nome == "Placa decorativa (seed)");
        }

        // =========================================================
        // 6) PRODUTO + INSUMOS
        // =========================================================
        await EnsureProdutoInsumo(db, produtoInsumoService,
            produto.Id, insumoMdfId, 1m, UnidadeMedida.Chapa);

        await EnsureProdutoInsumo(db, produtoInsumoService,
            produto.Id, insumoColaId, 50m, UnidadeMedida.Mililitro);

        await EnsureProdutoInsumo(db, produtoInsumoService,
            produto.Id, insumoEmbalagemId, 1m, UnidadeMedida.Unidade);
    }

    // =========================================================
    // HELPERS
    // =========================================================

    private static async Task EnsureAdminAsync(IServiceScope scope)
    {
        var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();

        var email = config["SeedAdmin:Email"] ?? "admin@local.com";
        var password = config["SeedAdmin:Password"] ?? "Admin@123";

        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        const string role = "Admin";

        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));

        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(user, password);
        }

        if (!await userManager.IsInRoleAsync(user, role))
            await userManager.AddToRoleAsync(user, role);
    }

    private static async Task EnsureDecimalParametro(
        AppDbContext db,
        int categoriaId,
        string chave,
        string nome,
        decimal valor)
    {
        var existe = await db.ParametrosSistema
            .AnyAsync(p => p.Chave == chave);

        if (existe) return;

        db.ParametrosSistema.Add(new ParameterSystem
        {
            CategoriaParametroId = categoriaId,
            Chave = chave,
            Nome = nome,
            TipoValor = TipoValor.Decimal,
            ValorDecimal = valor,
            Ativo = true
        });

        await db.SaveChangesAsync();
    }

    private static async Task<int> EnsureInsumo(
        ISuppplyService service,
        AppDbContext db,
        string nome,
        UnidadeMedida unidade,
        decimal preco)
    {
        var existente = await db.Insumos
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Nome == nome);

        if (existente is not null)
            return existente.Id;

        await service.CreateAsync(new CreateSupplyDto
        {
            Nome = nome,
            Tipo = TipoInsumo.Material,
            Unidade = unidade,
            PrecoUnitario = preco,
            Estoque = 100,
            Observacao = "Seed DEV"
        });

        return await db.Insumos
            .AsNoTracking()
            .Where(i => i.Nome == nome)
            .Select(i => i.Id)
            .FirstAsync();
    }

    private static async Task EnsureProdutoInsumo(
        AppDbContext db,
        IProductSupplyService service,
        int produtoId,
        int insumoId,
        decimal quantidade,
        UnidadeMedida unidade)
    {
        var existe = await db.ProdutoInsumos.AnyAsync(pi =>
            pi.ProductId == produtoId &&
            pi.SupplyId == insumoId);

        if (existe) return;

        await service.CreateAsync(new CreateProductSupplyDto
        {
            ProductId = produtoId,
            SupplyId = insumoId,
            Quantidade = quantidade,
            UnidadeMedida = unidade
        });
    }
}

