namespace LiPi.Dto.Weather;

public readonly record struct GeoResult
{
    public double Latitude { get; init; }
    public double Longitude { get; init; }
    public string? Location { get; init; }
    public string? Country { get; init; }
    public string? State { get; init; }
    public string? County { get; init; }
    public string? Timezone { get; init; }
}
