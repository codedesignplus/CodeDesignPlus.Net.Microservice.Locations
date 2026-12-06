namespace CodeDesignPlus.Net.Microservice.Locations.Application.Neighborhood.Commands.DeleteNeighborhood;

/// <summary>
/// Deletes a neighborhood from the location catalog.
/// </summary>
/// <param name="Id">The identifier of the neighborhood. <example>0731be26-dc9d-5c88-a711-d17883ccd98a</example></param>
[DtoGenerator]
public record DeleteNeighborhoodCommand(Guid Id) : ICommand;

public class Validator : AbstractValidator<DeleteNeighborhoodCommand>
{
    public Validator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
