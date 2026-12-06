namespace CodeDesignPlus.Net.Microservice.Locations.Application.Neighborhood.Commands.UpdateNeighborhood;

/// <summary>
/// Updates a neighborhood of the location catalog.
/// </summary>
/// <param name="Id">The identifier of the neighborhood. The route sets it; the value in the body is ignored. <example>0731be26-dc9d-5c88-a711-d17883ccd98a</example></param>
/// <param name="Name">The name of the neighborhood. <example>Santa Rita</example></param>
/// <param name="IdLocality">The identifier of the locality the neighborhood belongs to. The locality must exist. <example>510469d8-c962-4fde-a5fe-b048f4ad801e</example></param>
/// <param name="IsActive">Whether the neighborhood can be chosen in new forms. Inactive ones stay on the records that already use them. <example>true</example></param>
[DtoGenerator]
public record UpdateNeighborhoodCommand(Guid Id, string Name, Guid IdLocality, bool IsActive) : ICommand;

public class Validator : AbstractValidator<UpdateNeighborhoodCommand>
{
    public Validator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(FieldLength.Name);
        RuleFor(x => x.IdLocality).NotEmpty();
    }
}
