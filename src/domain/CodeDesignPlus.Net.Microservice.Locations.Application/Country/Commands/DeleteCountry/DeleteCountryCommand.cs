namespace CodeDesignPlus.Net.Microservice.Locations.Application.Country.Commands.DeleteCountry;

/// <summary>
/// Deletes a country from the location catalog.
/// </summary>
/// <param name="Id">The identifier of the country. <example>69191570-f690-4b95-abcd-3c004fc24d8b</example></param>
[DtoGenerator]
public record DeleteCountryCommand(Guid Id) : ICommand;

public class Validator : AbstractValidator<DeleteCountryCommand>
{
    public Validator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
