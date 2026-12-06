using CodeDesignPlus.Net.Microservice.Locations.Domain.ValueObjects;

namespace CodeDesignPlus.Net.Microservice.Locations.Application.Timezone.DataTransferObjects;

/// <summary>
/// An IANA time zone, with its UTC offsets and location.
/// </summary>
public class TimezoneDto : IDtoBase
{
    /// <summary>
    /// The identifier of the time zone.
    /// </summary>
    /// <example>8ac82fd2-c91d-4edf-9464-5a4e141b539b</example>
    public required Guid Id { get; set; }

    /// <summary>
    /// The IANA name of the time zone.
    /// </summary>
    /// <example>America/Bogota</example>
    public required string Name { get; set; }

    /// <summary>
    /// Other IANA names of the same time zone. May be empty.
    /// </summary>
    /// <example>[]</example>
    public List<string> Aliases { get; set; } = [];

    /// <summary>
    /// Where the time zone is: its country and the coordinates of its reference city.
    /// </summary>
    /// <example>{"countryCode": "CO", "countryName": "Colombia", "latitude": 4.711, "longitude": -74.0721}</example>
    public Location Location { get; set; } = null!;

    /// <summary>
    /// The UTC offsets the time zone uses during the year; more than one when it has daylight saving time.
    /// </summary>
    /// <example>["-05:00"]</example>
    public List<string> Offsets { get; set; } = [];

    /// <summary>
    /// The UTC offset in force today.
    /// </summary>
    /// <example>-05:00</example>
    public string CurrentOffset { get; set; } = null!;

    /// <summary>
    /// Whether the time zone can be chosen in new forms.
    /// </summary>
    /// <example>true</example>
    public bool IsActive { get; set; }
}