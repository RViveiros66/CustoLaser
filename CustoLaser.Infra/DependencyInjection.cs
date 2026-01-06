using CustoLaser.Application.Interfaces;
using CustoLaser.Application.Interfaces.Quotes;
using CustoLaser.Application.Services;
using CustoLaser.Application.Services.Parameters;
using CustoLaser.Application.Services.Quotes;
using CustoLaser.Domain.Interfaces.Repositories;
using CustoLaser.Infra.Context;
using CustoLaser.Infra.Repositories;
using CustoLaser.Infra.Repositories.Parameters;
using CustoLaser.Infra.Repositories.Quotes;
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
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IProductSupplyRepository, ProductSupplyRepository>();
        services.AddScoped<IMachineRepository, MachineRepository>();
        services.AddScoped<IQuoteRepository, QuoteRepository>();
        services.AddScoped<ISystemParameterRepository, SystemParameterRepository>();
        services.AddScoped<ICategoryParameterRepository, CategoryParameterRepository>();

        // Services
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IProductPriceService, ProductPriceService>();
        services.AddScoped<ISystemParameterService, SystemParameterService>();
        services.AddScoped<ICategoryParameterService, CategoryParameterService>();

        // Serviços que ficam na Infra (exceção)
        services.AddScoped<IQuoteService, QuoteService>();


        return services;
    }
}
