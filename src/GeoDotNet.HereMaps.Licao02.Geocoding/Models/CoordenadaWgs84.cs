using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace GeoDotNet.HereMaps.Licao02.Geocoding.Models;

/// <summary>
/// Representa uma coordenada geográfica no datum WGS 84 (EPSG:4326).
/// </summary>
public record CoordenadaWgs84
{
    public double Latitude { get; }
    public double Longitude { get; }

    public CoordenadaWgs84(double latitude, double longitude)
    {
        if (latitude is < -90.0 or > 90.0)
            throw new ArgumentOutOfRangeException(nameof(latitude), "Latitude deve estar entre -90° e +90° (EPSG:4326).");

        if (longitude is < -180.0 or > 180.0)
            throw new ArgumentOutOfRangeException(nameof(longitude), "Longitude deve estar entre -180° e +180° (EPSG:4326).");

        Latitude = latitude;
        Longitude = longitude;
    }

    /// <summary>
    /// Formata no padrão esperado pelas APIs REST do HERE Maps (Latitude,Longitude) usando ponto decimal.
    /// </summary>
    public string ParaHereApi() =>
        string.Format(CultureInfo.InvariantCulture, "{0:F6},{1:F6}", Latitude, Longitude);

    /// <summary>
    /// Formata no padrão OGC / GeoJSON [Longitude, Latitude].
    /// </summary>
    public string ParaGeoJson() =>
        JsonSerializer.Serialize(new[] { Math.Round(Longitude, 6), Math.Round(Latitude, 6) });

    /// <summary>
    /// Cria uma instância a partir de um array GeoJSON [Longitude, Latitude], evitando inversão de eixos.
    /// </summary>
    public static CoordenadaWgs84 DeGeoJson(double[] coordenadasGeoJson)
    {
        if (coordenadasGeoJson is not { Length: >= 2 })
            throw new ArgumentException("O array GeoJSON deve conter ao menos [longitude, latitude].");

        // No GeoJSON, índice 0 é Longitude e índice 1 é Latitude
        return new CoordenadaWgs84(latitude: coordenadasGeoJson[1], longitude: coordenadasGeoJson[0]);
    }

    /// <summary>
    /// Converte uma string no formato DMS (ex: 23°33'01.9"S 46°37'59.9"W) para Graus Decimais.
    /// </summary>
    public static bool TentarConverterDms(string dms, out CoordenadaWgs84? resultado)
    {
        resultado = null;
        var regex = new Regex(@"(\d+)°(\d+)'([\d.]+)""([NS])\s+(\d+)°(\d+)'([\d.]+)""([EW])", RegexOptions.IgnoreCase);
        var match = regex.Match(dms.Trim());

        if (!match.Success) return false;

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