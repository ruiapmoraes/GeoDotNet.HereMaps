using GeoDotNet.HereMaps.Licao02.Geocoding.Models;
using GeoDotNet.HereMaps.Licao02.Geocoding.Options;
using Microsoft.Extensions.Options;

namespace GeoDotNet.HereMaps.Licao02.Geocoding.Services;

public sealed class HereGeocodingClient(
    HttpClient httpClient,
    IOptions<HereMapsOptions> options)
{
    private readonly HereMapsOptions _options = options.Value;

    public async Task<string> ObterEnderecoAsync(CoordenadaWgs84 coordenada, CancellationToken ct = default)
    {
        var urlRelativa = $"?at={coordenada.ParaHereApi()}&apiKey={_options.ApiKey}";
        using var response = await httpClient.GetAsync(urlRelativa, ct);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync(ct);
    }

    public async Task<HereGeocodeItem?> ObterEnderecoPrincipalAsync(
        CoordenadaWgs84 coordenada,
        string idioma = "pt-BR",
        CancellationToken ct = default) 
    {
        var urlRelativa = $"?at={coordenada.ParaHereApi()}&lang={idioma}&apiKey={_options.ApiKey}";

        var resposta = await httpClient.GetFromJsonAsync<HereRevGeocodeResponse>(urlRelativa, ct);

        return resposta?.Items.FirstOrDefault();
    }
}