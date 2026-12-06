namespace CodeDesignPlus.Net.Microservice.Locations.Application.Region.Commands.DeleteRegion;

/// <summary>
/// Deletes a region from the location catalog.
/// </summary>
/// <param name="Id">The identifier of the region. <example>2083be70-3610-4e44-84a6-25246649f610</example></param>
[DtoGenerator]
public record DeleteRegionCommand(Guid Id) : ICommand;

public class Validator : AbstractValidator<DeleteRegionCommand>
{
    public Validator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
