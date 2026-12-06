namespace CodeDesignPlus.Net.Microservice.Locations.Application.Locality.Commands.UpdateLocality;

/// <summary>
/// Updates a locality of the location catalog.
/// </summary>
/// <param name="Id">The identifier of the locality. The route sets it; the value in the body is ignored. <example>510469d8-c962-4fde-a5fe-b048f4ad801e</example></param>
/// <param name="Name">The name of the locality. <example>Comuna 2</example></param>
/// <param name="IdCity">The identifier of the city the locality belongs to. The city must exist. <example>c333a94c-2431-43b0-b592-978b368ed1b0</example></param>
/// <param name="IsActive">Whether the locality can be chosen in new forms. Inactive ones stay on the records that already use them. <example>true</example></param>
[DtoGenerator]
public record UpdateLocalityCommand(Guid Id, string Name, Guid IdCity, bool IsActive) : ICommand;

public class Validator : AbstractValidator<UpdateLocalityCommand>
{
    public Validator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(FieldLength.Name);
        RuleFor(x => x.IdCity).NotEmpty();
    }
}
