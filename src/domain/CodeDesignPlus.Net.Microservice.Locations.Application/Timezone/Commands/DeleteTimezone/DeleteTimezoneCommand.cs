namespace CodeDesignPlus.Net.Microservice.Locations.Application.Timezone.Commands.DeleteTimezone;

/// <summary>
/// Deletes a time zone from the location catalog.
/// </summary>
/// <param name="Id">The identifier of the time zone. <example>8ac82fd2-c91d-4edf-9464-5a4e141b539b</example></param>
[DtoGenerator]
public record DeleteTimezoneCommand(Guid Id) : ICommand;

public class Validator : AbstractValidator<DeleteTimezoneCommand>
{
    public Validator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
