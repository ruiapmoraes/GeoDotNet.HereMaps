using System.ComponentModel.DataAnnotations;

namespace GeoDotNet.HereMaps.Licao02.Geocoding.Options;

public sealed class HereMapsOptions
{
    public const string SectionName = "HereMaps";

    [Required(ErrorMessage = "Chave de API não configurada. Defina a variável de ambiente 'HERE_API_KEY' ou preencha 'HereMaps:ApiKey' no appsettings.json.")]
    public string ApiKey { get; set; } = string.Empty;

    [Required, Url]
    public string RevGeocodeBaseUrl { get; set; } = "https://revgeocode.search.hereapi.com/v1/revgeocode";
}
