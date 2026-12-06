namespace CodeDesignPlus.Net.Microservice.Locations.Application.Country.DataTransferObjects;

/// <summary>
/// A country of the catalog, with its ISO 3166-1 codes, dialing prefix, official currency and main time zone.
/// </summary>
public class CountryDto : IDtoBase
{
    /// <summary>
    /// The identifier of the country.
    /// </summary>
    /// <example>69191570-f690-4b95-abcd-3c004fc24d8b</example>
    public Guid Id { get; set; }

    /// <summary>
    /// The name of the country.
    /// </summary>
    /// <example>Colombia</example>
    public string Name { get; set; } = null!;

    /// <summary>
    /// The ISO 3166-1 alpha-2 code: two letters.
    /// </summary>
    /// <example>CO</example>
    public string Alpha2 { get; set; } = null!;

    /// <summary>
    /// The ISO 3166-1 alpha-3 code: three letters.
    /// </summary>
    /// <example>COL</example>
    public string Alpha3 { get; set; } = null!;

    /// <summary>
    /// The ISO 3166-1 numeric code.
    /// </summary>
    /// <example>170</example>
    public string Code { get; set; } = null!;

    /// <summary>
    /// The international dialing prefix: a plus sign followed by 1 to 4 digits.
    /// </summary>
    /// <example>+57</example>
    public string PhoneCode { get; set; } = null!;

    /// <summary>
    /// The capital of the country. May be <c>null</c>.
    /// </summary>
    /// <example>Bogotá</example>
    public string? Capital { get; set; }

    /// <summary>
    /// The identifier of the official currency of the country.
    /// </summary>
    /// <example>1e8f4d27-f5bf-4d93-92a8-ecc4719aba3b</example>
    public Guid IdCurrency { get; set; }

    /// <summary>
    /// The IANA name of the main time zone of the country.
    /// </summary>
    /// <example>America/Bogota</example>
    public string Timezone { get; set; } = null!;

    /// <summary>
    /// The name of the country in its own language.
    /// </summary>
    /// <example>Colombia</example>
    public string NameNative { get; set; } = null!;

    /// <summary>
    /// The name of the region the country belongs to.
    /// </summary>
    /// <example>América</example>
    public string Region { get; set; } = null!;

    /// <summary>
    /// The name of the subregion the country belongs to.
    /// </summary>
    /// <example>América del Sur</example>
    public string SubRegion { get; set; } = null!;

    /// <summary>
    /// The latitude of the center of the country, between -90 and 90.
    /// </summary>
    /// <example>4</example>
    public double Latitude { get; set; }

    /// <summary>
    /// The longitude of the center of the country, between -180 and 180.
    /// </summary>
    /// <example>-72</example>
    public double Longitude { get; set; }

    /// <summary>
    /// The flag of the country, as an emoji. May be <c>null</c>.
    /// </summary>
    /// <example>🇨🇴</example>
    public string? Flag { get; set; }

    /// <summary>
    /// Whether the country can be chosen in new forms.
    /// </summary>
    /// <example>true</example>
    public bool IsActive { get; set; }
}