namespace CodeDesignPlus.Net.Microservice.Locations.Application.Currency.Commands.UpdateCurrency;

/// <summary>
/// Updates a currency of the location catalog.
/// </summary>
/// <param name="Id">The identifier of the currency. The route sets it; the value in the body is ignored. <example>1e8f4d27-f5bf-4d93-92a8-ecc4719aba3b</example></param>
/// <param name="Name">The name of the currency. <example>Peso colombiano</example></param>
/// <param name="Code">The ISO 4217 alphabetic code: three upper-case letters. <example>COP</example></param>
/// <param name="NumericCode">The ISO 4217 numeric code, from 1 to 999. <example>170</example></param>
/// <param name="DecimalDigits">The number of decimal digits of the minor unit, from 0 to 4. <example>2</example></param>
/// <param name="Symbol">The symbol shown next to amounts (up to 10 characters). <example>$</example></param>
/// <param name="IsActive">Whether the currency can be chosen in new forms. Inactive ones stay on the records that already use them. <example>true</example></param>
[DtoGenerator]
public record UpdateCurrencyCommand(Guid Id, string Name, string Code, short NumericCode, short DecimalDigits, string Symbol, bool IsActive) : ICommand;

public class Validator : AbstractValidator<UpdateCurrencyCommand>
{
    public Validator()
    {
        RuleFor(x => x.Id).NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(FieldLength.Name);

        RuleFor(x => x.Code)
            .NotEmpty()
            .Length(3)
            .Matches(@"^[A-Z]{3}$").WithErrorCode(Errors.CurrencyCodeFormatInvalid.Code);

        RuleFor(x => x.NumericCode)
            .InclusiveBetween((short)1, (short)999);

        RuleFor(x => x.DecimalDigits)
            .InclusiveBetween((short)0, (short)4);

        RuleFor(x => x.Symbol)
            .NotEmpty()
            .MaximumLength(10);
    }
}
