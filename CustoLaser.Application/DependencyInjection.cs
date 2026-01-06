using CustoLaser.Application.Interfaces;
using CustoLaser.Application.Interfaces.Quotes;
using CustoLaser.Application.Services;
using CustoLaser.Application.Services.Quotes;
using Microsoft.Extensions.DependencyInjection;

namespace CustoLaser.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ISuppplyService, SupplyService>();
        services.AddScoped<IProdutoInsumoService, ProdutoInsumoService>();
        services.AddScoped<IProdutoPrecoService, ProdutoPrecoService>();
        services.AddScoped<IMachineService, MachineService>();
        services.AddScoped<IQuoteService, QuoteService>();

        return services;
    }
}


