namespace CodeDesignPlus.Net.Microservice.Locations.Application.City.Commands.UpdateCity;

/// <summary>
/// Updates a city of the location catalog.
/// </summary>
/// <param name="Id">The identifier of the city. The route sets it; the value in the body is ignored. <example>c333a94c-2431-43b0-b592-978b368ed1b0</example></param>
/// <param name="IdState">The identifier of the state the city belongs to. The state must exist. <example>b93c7a8b-23b7-4ece-8304-214086ef9426</example></param>
/// <param name="Name">The name of the city. <example>SANTIAGO DE CALI</example></param>
/// <param name="Timezone">The IANA name of the time zone of the city (up to 100 characters). <example>America/Bogota</example></param>
/// <param name="IsActive">Whether the city can be chosen in new forms. Inactive ones stay on the records that already use them. <example>true</example></param>
[DtoGenerator]
public record UpdateCityCommand(Guid Id, Guid IdState, string Name, string Timezone, bool IsActive) : ICommand;

public class Validator : AbstractValidator<UpdateCityCommand>
{
    public Validator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.IdState).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(FieldLength.Name);
        RuleFor(x => x.Timezone).NotEmpty().MaximumLength(100);
    }
}
