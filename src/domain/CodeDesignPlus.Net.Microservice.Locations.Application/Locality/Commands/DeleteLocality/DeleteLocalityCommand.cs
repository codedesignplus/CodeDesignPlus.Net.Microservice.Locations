namespace CodeDesignPlus.Net.Microservice.Locations.Application.Locality.Commands.DeleteLocality;

/// <summary>
/// Deletes a locality from the location catalog.
/// </summary>
/// <param name="Id">The identifier of the locality. <example>510469d8-c962-4fde-a5fe-b048f4ad801e</example></param>
[DtoGenerator]
public record DeleteLocalityCommand(Guid Id) : ICommand;

public class Validator : AbstractValidator<DeleteLocalityCommand>
{
    public Validator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
