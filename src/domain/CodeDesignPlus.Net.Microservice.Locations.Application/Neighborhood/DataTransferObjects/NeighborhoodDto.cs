namespace CodeDesignPlus.Net.Microservice.Locations.Application.Neighborhood.DataTransferObjects;

/// <summary>
/// A neighborhood of a locality.
/// </summary>
public class NeighborhoodDto : IDtoBase
{
    /// <summary>
    /// The identifier of the neighborhood.
    /// </summary>
    /// <example>0731be26-dc9d-5c88-a711-d17883ccd98a</example>
    public required Guid Id { get; set; }

    /// <summary>
    /// The identifier of the locality the neighborhood belongs to.
    /// </summary>
    /// <example>510469d8-c962-4fde-a5fe-b048f4ad801e</example>
    public Guid IdLocality { get; set; }

    /// <summary>
    /// The name of the neighborhood.
    /// </summary>
    /// <example>Santa Rita</example>
    public required string Name { get; set; }

    /// <summary>
    /// Whether the neighborhood can be chosen in new forms.
    /// </summary>
    /// <example>true</example>
    public bool IsActive { get; set; }
}