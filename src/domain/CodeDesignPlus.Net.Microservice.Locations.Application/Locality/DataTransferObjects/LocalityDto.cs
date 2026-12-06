namespace CodeDesignPlus.Net.Microservice.Locations.Application.Locality.DataTransferObjects;

/// <summary>
/// A locality of a city: a subdivision such as a comuna, a localidad or a zone.
/// </summary>
public class LocalityDto : IDtoBase
{
    /// <summary>
    /// The identifier of the locality.
    /// </summary>
    /// <example>510469d8-c962-4fde-a5fe-b048f4ad801e</example>
    public required Guid Id { get; set; }

    /// <summary>
    /// The identifier of the city the locality belongs to.
    /// </summary>
    /// <example>c333a94c-2431-43b0-b592-978b368ed1b0</example>
    public Guid IdCity { get; set; }

    /// <summary>
    /// The name of the locality.
    /// </summary>
    /// <example>Comuna 2</example>
    public required string Name { get; set; }

    /// <summary>
    /// Whether the locality can be chosen in new forms.
    /// </summary>
    /// <example>true</example>
    public bool IsActive { get; set; }
}