namespace CodeDesignPlus.Net.Microservice.Locations.Application.Currency.DataTransferObjects;

/// <summary>
/// A currency of the catalog, with its ISO 4217 codes and how its amounts are written.
/// </summary>
public class CurrencyDto : IDtoBase
{
    /// <summary>
    /// The identifier of the currency.
    /// </summary>
    /// <example>1e8f4d27-f5bf-4d93-92a8-ecc4719aba3b</example>
    public required Guid Id { get; set; }

    /// <summary>
    /// The ISO 4217 alphabetic code: three upper-case letters.
    /// </summary>
    /// <example>COP</example>
    public required string Code { get; set; }

    /// <summary>
    /// The ISO 4217 numeric code, from 1 to 999.
    /// </summary>
    /// <example>170</example>
    public required short NumericCode { get; set; }

    /// <summary>
    /// The number of decimal digits of the minor unit, from 0 to 4.
    /// </summary>
    /// <example>2</example>
    public required short DecimalDigits { get; set; }

    /// <summary>
    /// The symbol shown next to amounts.
    /// </summary>
    /// <example>$</example>
    public required string Symbol { get; set; }

    /// <summary>
    /// The name of the currency.
    /// </summary>
    /// <example>Peso colombiano</example>
    public required string Name { get; set; }

    /// <summary>
    /// Whether the currency can be chosen in new forms.
    /// </summary>
    /// <example>true</example>
    public bool IsActive { get; set; }
}