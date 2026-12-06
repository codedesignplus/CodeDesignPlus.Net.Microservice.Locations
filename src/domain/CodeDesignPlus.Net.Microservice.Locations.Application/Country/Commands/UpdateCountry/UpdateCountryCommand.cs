namespace CodeDesignPlus.Net.Microservice.Locations.Application.Country.Commands.UpdateCountry;

/// <summary>
/// Updates a country of the location catalog.
/// </summary>
/// <param name="Id">The identifier of the country. The route sets it; the value in the body is ignored. <example>69191570-f690-4b95-abcd-3c004fc24d8b</example></param>
/// <param name="Name">The name of the country. <example>Colombia</example></param>
/// <param name="Alpha2">The ISO 3166-1 alpha-2 code: two letters. <example>CO</example></param>
/// <param name="Alpha3">The ISO 3166-1 alpha-3 code: three letters. <example>COL</example></param>
/// <param name="Code">The ISO 3166-1 numeric code. <example>170</example></param>
/// <param name="PhoneCode">The international dialing prefix: a plus sign followed by 1 to 4 digits. <example>+57</example></param>
/// <param name="Capital">The capital of the country (up to 100 characters). Optional. <example>Bogotá</example></param>
/// <param name="IdCurrency">The identifier of the official currency of the country. It must exist in the currency catalog. <example>1e8f4d27-f5bf-4d93-92a8-ecc4719aba3b</example></param>
/// <param name="Timezone">The IANA name of the main time zone of the country (up to 100 characters). <example>America/Bogota</example></param>
/// <param name="NameNative">The name of the country in its own language (up to 100 characters). <example>Colombia</example></param>
/// <param name="Region">The name of the region the country belongs to (up to 100 characters). <example>América</example></param>
/// <param name="SubRegion">The name of the subregion the country belongs to (up to 100 characters). <example>América del Sur</example></param>
/// <param name="Latitude">The latitude of the center of the country, between -90 and 90. <example>4</example></param>
/// <param name="Longitude">The longitude of the center of the country, between -180 and 180. <example>-72</example></param>
/// <param name="Flag">The flag of the country, as an emoji. Optional. <example>🇨🇴</example></param>
/// <param name="IsActive">Whether the country can be chosen in new forms. Inactive ones stay on the records that already use them. <example>true</example></param>
[DtoGenerator]
public record UpdateCountryCommand(Guid Id, string Name, string Alpha2, string Alpha3, string Code, string PhoneCode, string? Capital, Guid IdCurrency, string Timezone, string NameNative, string Region, string SubRegion, double Latitude, double Longitude, string? Flag, bool IsActive) : ICommand;

public class Validator : AbstractValidator<UpdateCountryCommand>
{
    public Validator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(FieldLength.Name);
        RuleFor(x => x.Alpha2).NotEmpty().Length(2);
        RuleFor(x => x.Alpha3).NotEmpty().Length(3);
        RuleFor(x => x.PhoneCode).NotEmpty().Matches(@"^\+[0-9]{1,4}$").WithErrorCode(Errors.PhoneCodeFormatIsInvalid.Code);
        RuleFor(x => x.Capital).MaximumLength(100);
        RuleFor(x => x.IdCurrency).NotEmpty();
        RuleFor(x => x.Timezone).NotEmpty().MaximumLength(100);
        RuleFor(x => x.NameNative).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Region).NotEmpty().MaximumLength(100);
        RuleFor(x => x.SubRegion).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Latitude).InclusiveBetween(-90, 90);
        RuleFor(x => x.Longitude).InclusiveBetween(-180, 180);
        RuleFor(x => x.Flag).MaximumLength(100);
        RuleFor(x => x.Code).NotEmpty();
    }
}
