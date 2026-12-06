namespace CodeDesignPlus.Net.Microservice.Locations.Application.Region.Commands.UpdateRegion;

/// <summary>
/// Updates a region of the location catalog.
/// </summary>
/// <param name="Id">The identifier of the region. The route sets it; the value in the body is ignored. <example>2083be70-3610-4e44-84a6-25246649f610</example></param>
/// <param name="Name">The name of the region. Countries refer to their region by this name. <example>América</example></param>
/// <param name="SubRegions">The subregions of the region; at least one. <example>["América del Norte", "América Central", "Caribe", "América del Sur"]</example></param>
/// <param name="IsActive">Whether the region can be chosen in new forms. Inactive ones stay on the records that already use them. <example>true</example></param>
[DtoGenerator]
public record UpdateRegionCommand(Guid Id, string Name, List<string> SubRegions, bool IsActive) : ICommand;

public class Validator : AbstractValidator<UpdateRegionCommand>
{
    public Validator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.SubRegions).NotEmpty();
    }
}
