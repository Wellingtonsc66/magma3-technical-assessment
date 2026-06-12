using Magma3.Application.Interfaces;
using Magma3.Application.Services;
using Magma3.Infrastructure.Force1;
using Magma3.Infrastructure.Integrations;
using Magma3.Infrastructure.Mongo;
using Magma3.Infrastructure.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Magma3.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddAssessmentServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<Force1Options>(configuration.GetSection(Force1Options.SectionName));
        services.Configure<MongoDbOptions>(configuration.GetSection(MongoDbOptions.SectionName));
        services.Configure<GoogleMapsOptions>(configuration.GetSection(GoogleMapsOptions.SectionName));
        services.Configure<DocuSignOptions>(configuration.GetSection(DocuSignOptions.SectionName));
        services.Configure<MicrosoftGraphOptions>(configuration.GetSection(MicrosoftGraphOptions.SectionName));

        services.AddSingleton<IProdutoService, ProdutoService>();
        services.AddScoped<IAssetCommunicationService, AssetCommunicationService>();
        services.AddScoped<IClienteService, MongoClienteService>();
        services.AddScoped<IDocuSignService, DocuSignService>();
        services.AddScoped<IMicrosoftGraphService, MicrosoftGraphService>();

        services.AddHttpClient<IForce1AssetsClient, Force1ApiClient>((serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<Microsoft.Extensions.Options.IOptions<Force1Options>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl.TrimEnd('/'));
        });

        services.AddHttpClient<IGoogleMapsService, GoogleMapsService>((serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<Microsoft.Extensions.Options.IOptions<GoogleMapsOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl.TrimEnd('/') + "/");
        });

        return services;
    }
}
