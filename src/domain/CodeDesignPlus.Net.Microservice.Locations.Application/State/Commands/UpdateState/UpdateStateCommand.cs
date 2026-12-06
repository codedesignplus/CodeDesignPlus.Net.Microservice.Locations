namespace CodeDesignPlus.Net.Microservice.Locations.Application.State.Commands.UpdateState;

/// <summary>
/// Updates a state of the location catalog.
/// </summary>
/// <param name="Id">The identifier of the state. The route sets it; the value in the body is ignored. <example>b93c7a8b-23b7-4ece-8304-214086ef9426</example></param>
/// <param name="IdCountry">The identifier of the country the state belongs to. The country must exist. <example>69191570-f690-4b95-abcd-3c004fc24d8b</example></param>
/// <param name="Code">The code of the state in the country's official table (up to 3 characters); in Colombia, the DANE code of the department. <example>76</example></param>
/// <param name="Name">The name of the state. <example>VALLE DEL CAUCA</example></param>
/// <param name="IsActive">Whether the state can be chosen in new forms. Inactive ones stay on the records that already use them. <example>true</example></param>
[DtoGenerator]
public record UpdateStateCommand(Guid Id, Guid IdCountry, string Code, string Name, bool IsActive) : ICommand;

public class Validator : AbstractValidator<UpdateStateCommand>
{
    public Validator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.IdCountry).NotEmpty();
        RuleFor(x => x.Code).NotEmpty().MaximumLength(3);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(FieldLength.Name);
    }
}
