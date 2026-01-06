using AutoMapper;
using CustoLaser.Application.Interfaces;
using CustoLaser.Application.Interfaces.Quotes;
using CustoLaser.Application.Services;
using CustoLaser.Application.Services.Quotes;
using CustoLaser.Application.Services.Parametros;
using CustoLaser.Domain.Interfaces.Repositories;
using CustoLaser.Infra.Context;
using CustoLaser.Infra.Repositories;
using CustoLaser.Infra.Repositories.Quotes;
using CustoLaser.Infra.Repositories.Parametros;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CustoLaser.Infra;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"))
        );

        // AutoMapper (FORMA CORRETA ATUAL)
        services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

        // Repositórios
        services.AddScoped<ISupplyRepository, SuppplyRepository>();
        services.AddScoped<IProdutoRepository, ProdutoRepository>();
        services.AddScoped<IProdutoInsumoRepository, ProdutoInsumoRepository>();
        services.AddScoped<IMaquinaRepository, MaquinaRepository>();
        services.AddScoped<IQuoteRepository, QuoteRepository>();
        services.AddScoped<IParametroSistemaRepository, ParametroSistemaRepository>();
        services.AddScoped<ICategoriaParametroRepository, CategoriaParametroRepository>();

        // Services
        services.AddScoped<IProdutoService, ProdutoService>();
        services.AddScoped<IProdutoPrecoService, ProdutoPrecoService>();
        services.AddScoped<IParametroSistemaService, ParametroSistemaService>();
        services.AddScoped<ICategoriaParametroService, CategoriaParametroService>();

        // Serviços que ficam na Infra (exceção)
        services.AddScoped<IQuoteService, QuoteService>();


        return services;
    }
}
