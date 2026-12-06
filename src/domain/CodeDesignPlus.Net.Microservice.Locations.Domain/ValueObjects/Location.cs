using Newtonsoft.Json;

namespace CodeDesignPlus.Net.Microservice.Locations.Domain.ValueObjects;

/// <summary>
/// Where a time zone is: its country and the coordinates of its reference city.
/// </summary>
public sealed partial class Location
{
    /// <summary>
    /// The ISO 3166-1 alpha-2 code of the country.
    /// </summary>
    /// <example>CO</example>
    public string CountryCode { get; private set; }

    /// <summary>
    /// The name of the country.
    /// </summary>
    /// <example>Colombia</example>
    public string CountryName { get; private set; }

    /// <summary>
    /// The latitude of the reference city, between -90 and 90.
    /// </summary>
    /// <example>4.711</example>
    public double Latitude { get; private set; }

    /// <summary>
    /// The longitude of the reference city, between -180 and 180.
    /// </summary>
    /// <example>-74.0721</example>
    public double Longitude { get; private set; }

    [JsonConstructor]
    public Location(string countryCode, string countryName,  double latitude, double longitude)
    {
        DomainGuard.IsNullOrEmpty(countryCode, Errors.CountryCodeIsRequired);
        DomainGuard.IsNullOrEmpty(countryName, Errors.CountryNameIsRequired);

        this.CountryCode = countryCode;
        this.CountryName = countryName;
        this.Latitude = latitude;
        this.Longitude = longitude;
    }

    public static Location Create(string countryCode, string countryName, double latitude, double longitude)
    {
        return new Location(countryCode, countryName, latitude, longitude);
    }
}
