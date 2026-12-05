using Microsoft.Extensions.Configuration;
using System.Globalization;
using System.Text.RegularExpressions;

var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables()
    .Build();

string revGeocodeUrl = configuration["HereMaps:RevGeocodeBaseUrl"]
    ?? "https://revgeocode.search.hereapi.com/v1/revgeocode";

// 1ª opção: Variável de ambiente HERE_API_KEY
// 2ª opção (fallback): Chave "HereMaps:ApiKey" no appsettings.json
var hereApiKey = Environment.GetEnvironmentVariable("HERE_API_KEY");

if (string.IsNullOrWhiteSpace(hereApiKey))
    hereApiKey = configuration["HereMaps:ApiKey"];

if (string.IsNullOrWhiteSpace(hereApiKey))
    throw new InvalidOperationException(
        "Chave de API não configurada. Defina a variável de ambiente 'HERE_API_KEY' ou preencha 'HereMaps:ApiKey' no appsettings.json.");

Console.WriteLine("=== Validador e Formatador Geoespacial (EPSG: 4326 / HERE Maps) ===");

// 1. Exemplo de entrada em Graus Decimais (Marco Zero - SP)
var marcoZero = new CoordenadaWgs84(-23.55052, -46.633308);
ExibirFormatos(marcoZero, "Marco Zero (São Paulo)");

// 2. Exemplo de conversão de DMS (Graus, Minutos, Segundos) para Decimal
string leituraGpsDms = "23°33'01.87\"S 46°37'59.91\"W";
Console.WriteLine($"Convertendo leitura DMS: {leituraGpsDms}");

if (CoordenadaWgs84.TentarConverterDms(leituraGpsDms, out var coordConvertida))
    ExibirFormatos(coordConvertida!, "Sensor GPS Convertido");

// 3. Exemplo de prevenção de bug: extraindo de um array GeoJSON [Longitude, Latitude]
double[] pontoGeoJson = [-46.633308, -23.55052]; // [Longitude, Latitude]
var coordDoGeoJson = CoordenadaWgs84.DeGeoJson(pontoGeoJson);
//Console.WriteLine($"URL pronta para HERE Reverse Geocoding:\nhttps://revgeocode.search.hereapi.com/v1/revgeocode?at={coordDoGeoJson.ParaHereApi()}&apiKey={hereApiKey}\n");
Console.WriteLine($"URL pronta para HERE Reverse Geocoding:\n{revGeocodeUrl}?at={coordDoGeoJson.ParaHereApi()}&apiKey={hereApiKey}\n");

// Métodos

static void ExibirFormatos(CoordenadaWgs84 coord, string titulo) 
{
    Console.WriteLine($"--- {titulo} ---");
    Console.WriteLine($"* Padrão HERE Maps (lat,lng): {coord.ParaHereApi()}");
    Console.WriteLine($"* Padrão GeoJSON [lng,lat] : {coord.ParaGeoJson()}");
}

/// <summary>
/// Representa uma coordenada geográfica no datum WGS 84 (EPSG:4326).
/// </summary>
public record CoordenadaWgs84 
{
    public double Latitude { get; }
    public double Longitude { get; }

    public CoordenadaWgs84(double latitude, double longitude)
    {
        if(latitude < -90 || latitude > 90)
            throw new ArgumentOutOfRangeException(nameof(latitude), "Latitude deve estar entre -90 e 90 graus.");

        if (longitude < -180 || longitude > 180)
            throw new ArgumentOutOfRangeException(nameof(longitude), "Longitude deve estar entre -180 e 180 graus.");

        Latitude = latitude;
        Longitude = longitude;
    }

    /// <summary>
    /// Formata no padrão esperado pelas APIs REST do HERE Maps (Latitude,Longitude) usando ponto decimal.
    /// </summary>
    /// <returns></returns>
    public string ParaHereApi() =>
        string.Format(CultureInfo.InvariantCulture, "{0:F6},{1:F6}", Latitude, Longitude);

    /// <summary>
    /// Formata no padrão OGC / GeoJSON [Longitude, Latitude].
    /// </summary>
    /// <returns></returns>
    public string ParaGeoJson() =>
        string.Format(CultureInfo.InvariantCulture, "[{0:F6},{1:F6}]", Longitude, Latitude);

    /// <summary>
    /// Cria uma instância a partir de um array GeoJSON [Longitude, Latitude], evitando inversão de eixos.    
    /// </summary>
    /// <param name="coordenadasGeoJson"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    public static CoordenadaWgs84 DeGeoJson(double[] coordenadasGeoJson) 
    {
        if(coordenadasGeoJson is not { Length: >= 2})
            throw new ArgumentException("Array GeoJSON deve conter pelo menos dois elementos: [Longitude, Latitude].", nameof(coordenadasGeoJson));

        //No GeoJson, indíce 0 é Longitude e indíce 1 é Latitude
        return new CoordenadaWgs84(latitude: coordenadasGeoJson[1], longitude: coordenadasGeoJson[0]);
    }

    public static bool TentarConverterDms(string dms, out CoordenadaWgs84? resultado)
    {
        resultado = null;
        var regex = new Regex(@"(\d+)°(\d+)'([\d.]+)""([NS])\s+(\d+)°(\d+)'([\d.]+)""([EW])", RegexOptions.IgnoreCase);
        var match = regex.Match(dms.Trim());

        if(!match.Success) 
            return false;

        double lat = ConverterParteParaDecimal(
            double.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture),
            double.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture),
            double.Parse(match.Groups[3].Value, CultureInfo.InvariantCulture),
            match.Groups[4].Value.ToUpperInvariant() == "S"
        );

        double lng = ConverterParteParaDecimal(
            double.Parse(match.Groups[5].Value, CultureInfo.InvariantCulture),
            double.Parse(match.Groups[6].Value, CultureInfo.InvariantCulture),
            double.Parse(match.Groups[7].Value, CultureInfo.InvariantCulture),
            match.Groups[8].Value.ToUpperInvariant() == "W"
        );

        resultado = new CoordenadaWgs84(lat, lng);
        return true;
    }

    private static double ConverterParteParaDecimal(double graus, double minutos, double segundos, bool negativo)
    {
        double valor = graus + (minutos / 60.0) + (segundos / 3600.0);
        return negativo ? -valor : valor;
    }
}
