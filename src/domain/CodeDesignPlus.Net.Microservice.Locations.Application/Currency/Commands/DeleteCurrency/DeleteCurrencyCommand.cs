namespace CodeDesignPlus.Net.Microservice.Locations.Application.Currency.Commands.DeleteCurrency;

/// <summary>
/// Deletes a currency from the location catalog.
/// </summary>
/// <param name="Id">The identifier of the currency. <example>1e8f4d27-f5bf-4d93-92a8-ecc4719aba3b</example></param>
[DtoGenerator]
public record DeleteCurrencyCommand(Guid Id) : ICommand;

public class Validator : AbstractValidator<DeleteCurrencyCommand>
{
    public Validator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
