using GeoDotNet.HereMaps.Licao02.Geocoding.Models;
using GeoDotNet.HereMaps.Licao02.Geocoding.Options;
using GeoDotNet.HereMaps.Licao02.Geocoding.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using System.Diagnostics.CodeAnalysis;

var builder = Host.CreateApplicationBuilder(args);

// 1. Padrão Options com a mesma regra de fallback da Lição 01:
// 1ª opção: Variável de ambiente HERE_API_KEY
// 2ª opção (fallback): Chave "HereMaps:ApiKey" no appsettings.json
// Validação Fail-Fast no arranque com ValidateOnStart()
builder.Services.AddOptions<HereMapsOptions>()
    .Bind(builder.Configuration.GetSection(HereMapsOptions.SectionName))
    .PostConfigure(options =>
    {
        var envKey = Environment.GetEnvironmentVariable("HERE_API_KEY");
        if (!string.IsNullOrWhiteSpace(envKey))
        {
            options.ApiKey = envKey;
        }
    })
    .ValidateDataAnnotations()
    .ValidateOnStart();

// 2. Configura o Typed Client no IHttpClientFactory
builder.Services.AddHttpClient<HereGeocodingClient>((sp, client) =>
{
    var hereOptions = sp.GetRequiredService<IOptions<HereMapsOptions>>().Value;
    client.BaseAddress = new Uri(hereOptions.RevGeocodeBaseUrl);
    client.Timeout = TimeSpan.FromSeconds(10);
});

using var host = builder.Build();

Console.WriteLine("=== HERE Reverse Geocoding com IOptions e IHttpClientFactory ===\n");

// Reaproveitando o exemplo de prevenção de bug com GeoJSON [Longitude, Latitude] da Lição 01
double[] pontoGeoJson = [-46.633308, -23.550520];
var coordMarcoZero = CoordenadaWgs84.DeGeoJson(pontoGeoJson);

var geocodingClient = host.Services.GetRequiredService<HereGeocodingClient>();

Console.WriteLine($"Consultando endereço para {coordMarcoZero.ParaHereApi()} (Marco Zero - SP)...\n");

// Trecho novo
var resultado = await geocodingClient.ObterEnderecoPrincipalAsync(coordMarcoZero);

if (resultado is null) 
{
    Console.WriteLine("Nenhum resultado encontrado para as coordenadas informadas.");
    return;
}

Console.WriteLine($"• Endereço Completo : {resultado.Address.Label}");
Console.WriteLine($"• Logradouro        : {resultado.Address.Street ?? "N/A"}, {resultado.Address.HouseNumber ?? "S/N"}");
Console.WriteLine($"• Bairro            : {resultado.Address.District ?? "N/A"}");
Console.WriteLine($"• Cidade / UF       : {resultado.Address.City} - {resultado.Address.StateCode}");
Console.WriteLine($"• CEP               : {resultado.Address.PostalCode ?? "N/A"}");
Console.WriteLine($"• Tipo de Resultado : {resultado.ResultType}");

var posicaoAjustada = resultado.Position.ParaCoordenadaWgs84();
Console.WriteLine($"• Ponto Ajustado    : {posicaoAjustada.ParaHereApi()} | GeoJSON: {posicaoAjustada.ParaGeoJson()}");

/*
var respostaJson = await geocodingClient.ObterEnderecoAsync(coordMarcoZero);
Console.WriteLine(respostaJson);
*/