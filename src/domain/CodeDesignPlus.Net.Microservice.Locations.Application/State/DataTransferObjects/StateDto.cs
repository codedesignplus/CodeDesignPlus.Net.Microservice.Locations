namespace CodeDesignPlus.Net.Microservice.Locations.Application.State.DataTransferObjects;

/// <summary>
/// A state of a country: the first-level division, a department in Colombia.
/// </summary>
public class StateDto : IDtoBase
{
    /// <summary>
    /// The identifier of the state.
    /// </summary>
    /// <example>b93c7a8b-23b7-4ece-8304-214086ef9426</example>
    public required Guid Id { get; set; }

    /// <summary>
    /// The identifier of the country the state belongs to.
    /// </summary>
    /// <example>69191570-f690-4b95-abcd-3c004fc24d8b</example>
    public Guid IdCountry { get; set; }

    /// <summary>
    /// The code of the state in the country's official table; in Colombia, the DANE code of the department.
    /// </summary>
    /// <example>76</example>
    public required string Code { get; set; }

    /// <summary>
    /// The name of the state.
    /// </summary>
    /// <example>VALLE DEL CAUCA</example>
    public required string Name { get; set; }

    /// <summary>
    /// Whether the state can be chosen in new forms.
    /// </summary>
    /// <example>true</example>
    public bool IsActive { get; set; }
}