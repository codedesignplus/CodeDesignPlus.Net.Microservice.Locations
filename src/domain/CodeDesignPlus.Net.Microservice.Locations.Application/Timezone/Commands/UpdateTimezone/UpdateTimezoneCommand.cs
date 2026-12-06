using CodeDesignPlus.Net.Microservice.Locations.Domain.ValueObjects;

namespace CodeDesignPlus.Net.Microservice.Locations.Application.Timezone.Commands.UpdateTimezone;

/// <summary>
/// Updates a time zone of the location catalog.
/// </summary>
/// <param name="Id">The identifier of the time zone. The route sets it; the value in the body is ignored. <example>8ac82fd2-c91d-4edf-9464-5a4e141b539b</example></param>
/// <param name="Name">The IANA name of the time zone. <example>America/Bogota</example></param>
/// <param name="Aliases">Other IANA names of the same time zone. May be empty. <example>[]</example></param>
/// <param name="Location">Where the time zone is: its country and the coordinates of its reference city. <example>{"countryCode": "CO", "countryName": "Colombia", "latitude": 4.711, "longitude": -74.0721}</example></param>
/// <param name="Offsets">The UTC offsets the time zone uses during the year; more than one when it has daylight saving time. <example>["-05:00"]</example></param>
/// <param name="CurrentOffset">The UTC offset in force today. <example>-05:00</example></param>
/// <param name="IsActive">Whether the time zone can be chosen in new forms. Inactive ones stay on the records that already use them. <example>true</example></param>
[DtoGenerator]
public record UpdateTimezoneCommand(Guid Id, string Name, List<string> Aliases, Location Location, List<string> Offsets, string CurrentOffset, bool IsActive) : ICommand;

public class Validator : AbstractValidator<UpdateTimezoneCommand>
{
    public Validator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(FieldLength.Name);
        RuleFor(x => x.Location).NotEmpty();
        RuleFor(x => x.Offsets).NotEmpty();
        RuleFor(x => x.CurrentOffset).NotEmpty();
        RuleFor(x => x.Aliases).NotNull();
    }
}
