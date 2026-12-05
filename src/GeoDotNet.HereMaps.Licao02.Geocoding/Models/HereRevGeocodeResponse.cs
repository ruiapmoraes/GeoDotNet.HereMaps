using System.Text.Json.Serialization;

namespace GeoDotNet.HereMaps.Licao02.Geocoding.Models;

public sealed record HereRevGeocodeResponse(
    [property: JsonPropertyName("items")] IReadOnlyList<HereGeocodeItem> Items
);

public sealed record HereGeocodeItem(
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("resultType")] string ResultType,
    [property: JsonPropertyName("address")] HereAddress Address,
    [property: JsonPropertyName("position")] HerePosition Position
);

public sealed record HereAddress(
    [property: JsonPropertyName("label")] string Label,
    [property: JsonPropertyName("countryCode")] string CountryCode,
    [property: JsonPropertyName("countryName")] string CountryName,
    [property: JsonPropertyName("stateCode")] string? StateCode,
    [property: JsonPropertyName("state")] string? State,
    [property: JsonPropertyName("city")] string? City,
    [property: JsonPropertyName("district")] string? District,
    [property: JsonPropertyName("street")] string? Street,
    [property: JsonPropertyName("postalCode")] string? PostalCode,
    [property: JsonPropertyName("houseNumber")] string? HouseNumber
);

public sealed record HerePosition(
    [property: JsonPropertyName("lat")] double Lat,
    [property: JsonPropertyName("lng")] double Lng
)
{
    /// <summary>
    /// Converte a posição retornada pelo HERE Maps de volta para o nosso domínio CoordenadaWgs84.
    /// </summary>
    public CoordenadaWgs84 ParaCoordenadaWgs84() => new(Lat, Lng);
}