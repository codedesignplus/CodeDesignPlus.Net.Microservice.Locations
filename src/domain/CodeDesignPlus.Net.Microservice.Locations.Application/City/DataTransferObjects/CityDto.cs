namespace CodeDesignPlus.Net.Microservice.Locations.Application.City.DataTransferObjects;

/// <summary>
/// A city or municipality of a state, with its time zone.
/// </summary>
public class CityDto : IDtoBase
{
    /// <summary>
    /// The identifier of the city.
    /// </summary>
    /// <example>c333a94c-2431-43b0-b592-978b368ed1b0</example>
    public required Guid Id { get; set; }

    /// <summary>
    /// The identifier of the state the city belongs to.
    /// </summary>
    /// <example>b93c7a8b-23b7-4ece-8304-214086ef9426</example>
    public required Guid IdState { get; set; }

    /// <summary>
    /// The name of the city.
    /// </summary>
    /// <example>SANTIAGO DE CALI</example>
    public required string Name { get; set; }

    /// <summary>
    /// The IANA name of the time zone of the city.
    /// </summary>
    /// <example>America/Bogota</example>
    public required string Timezone { get; set; }

    /// <summary>
    /// Whether the city can be chosen in new forms.
    /// </summary>
    /// <example>true</example>
    public bool IsActive { get; set; }
}