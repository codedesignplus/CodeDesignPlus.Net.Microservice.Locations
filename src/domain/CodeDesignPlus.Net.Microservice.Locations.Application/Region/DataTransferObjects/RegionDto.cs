namespace CodeDesignPlus.Net.Microservice.Locations.Application.Region.DataTransferObjects;

/// <summary>
/// A region of the world (a continent) with its subregions. Countries are grouped by region.
/// </summary>
public class RegionDto : IDtoBase
{
    /// <summary>
    /// The identifier of the region.
    /// </summary>
    /// <example>2083be70-3610-4e44-84a6-25246649f610</example>
    public required Guid Id { get; set; }

    /// <summary>
    /// The name of the region. Countries refer to their region by this name.
    /// </summary>
    /// <example>América</example>
    public required string Name { get; set; }

    /// <summary>
    /// The subregions of the region.
    /// </summary>
    /// <example>["América del Norte", "América Central", "Caribe", "América del Sur"]</example>
    public required List<string> SubRegions { get; set; } = [];

    /// <summary>
    /// Whether the region can be chosen in new forms.
    /// </summary>
    /// <example>true</example>
    public required bool IsActive { get; set; }
}