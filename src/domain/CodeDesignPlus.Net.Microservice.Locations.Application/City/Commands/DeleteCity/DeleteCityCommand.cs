namespace CodeDesignPlus.Net.Microservice.Locations.Application.City.Commands.DeleteCity;

/// <summary>
/// Deletes a city from the location catalog.
/// </summary>
/// <param name="Id">The identifier of the city. <example>c333a94c-2431-43b0-b592-978b368ed1b0</example></param>
[DtoGenerator]
public record DeleteCityCommand(Guid Id) : ICommand;

public class Validator : AbstractValidator<DeleteCityCommand>
{
    public Validator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
