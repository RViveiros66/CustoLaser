using CustoLaser.Application.Interfaces;
using CustoLaser.Application.Interfaces.Orcamentos;
using CustoLaser.Application.Services;
using CustoLaser.Application.Services.Orcamentos;
using Microsoft.Extensions.DependencyInjection;

namespace CustoLaser.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IInsumoService, InsumoService>();
        services.AddScoped<IProdutoInsumoService, ProdutoInsumoService>();
        services.AddScoped<IProdutoPrecoService, ProdutoPrecoService>();
        services.AddScoped<IMaquinaService, MaquinaService>();
        services.AddScoped<IOrcamentoService, OrcamentoService>();

        return services;
    }
}


