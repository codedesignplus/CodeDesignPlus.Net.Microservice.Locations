namespace CodeDesignPlus.Net.Microservice.Locations.Application.State.Commands.DeleteState;

/// <summary>
/// Deletes a state from the location catalog.
/// </summary>
/// <param name="Id">The identifier of the state. <example>b93c7a8b-23b7-4ece-8304-214086ef9426</example></param>
[DtoGenerator]
public record DeleteStateCommand(Guid Id) : ICommand;

public class Validator : AbstractValidator<DeleteStateCommand>
{
    public Validator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
