using System.ComponentModel;
using CodeDesignPlus.Net.Microservice.Locations.Application.Currency.Queries.GetAllCurrencies;
using Microsoft.AspNetCore.Authorization;
using CodeDesignPlus.Net.Core.Abstractions.Models.Pager;
using CodeDesignPlus.Net.Microservice.Locations.Application.Currency.DataTransferObjects;

namespace CodeDesignPlus.Net.Microservice.Locations.Rest.Controllers;

/// <summary>
/// Currencies: the ISO 4217 catalog. Each country points to its official currency, and amounts are written with its symbol and decimal digits.
/// </summary>
/// <remarks>
/// Reading the catalog needs no token; changing it needs one.
/// </remarks>
/// <param name="mediator">Mediator instance for sending commands and queries.</param>
/// <param name="mapper">Mapper instance for mapping between DTOs and commands/queries.</param>
[Route("api/[controller]")]
[ApiController]
[Description("Monedas")]
public class CurrencyController(IMediator mediator, IMapper mapper) : ControllerBase
{
    /// <summary>
    /// Lists the currencies
    /// </summary>
    /// <remarks>
    /// Filter, sort and page with the query parameters. For example, the active currencies by code: <c>filters=IsActive=true&amp;orderBy=Code</c>.
    /// </remarks>
    /// <param name="criteria">Filters, order and paging.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A page of currencies.</returns>
    [HttpGet]
    [Description("Consultar las monedas")]
    [AllowAnonymous]
    [ProducesResponseType<Pagination<CurrencyDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCurrencies([FromQuery] C.Criteria criteria, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAllCurrenciesQuery(criteria), cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Gets a currency
    /// </summary>
    /// <param name="id">The identifier of the currency.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The currency.</returns>
    [HttpGet("{id}")]
    [Description("Consultar una moneda por id")]
    [AllowAnonymous]
    [ProducesResponseType<CurrencyDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCurrencyById(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new FindCurrencyByIdQuery(id), cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Creates a currency
    /// </summary>
    /// <remarks>
    /// The currency is created active. The client generates the identifier, so the request can be sent again safely after a network failure: a second request with the same identifier changes nothing.
    /// </remarks>
    /// <param name="data">The currency.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The currency was created.</returns>
    [HttpPost]
    [Description("Crear una moneda")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> CreateCurrency([FromBody] CreateCurrencyDto data, CancellationToken cancellationToken)
    {
        await mediator.Send(mapper.Map<CreateCurrencyCommand>(data), cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Updates a currency
    /// </summary>
    /// <param name="id">The identifier of the currency.</param>
    /// <param name="data">The new data of the currency.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The currency was updated.</returns>
    [HttpPut("{id}")]
    [Description("Actualizar una moneda")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateCurrency(Guid id, [FromBody] UpdateCurrencyDto data, CancellationToken cancellationToken)
    {
        data.Id = id;

        await mediator.Send(mapper.Map<UpdateCurrencyCommand>(data), cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Deletes a currency
    /// </summary>
    /// <remarks>
    /// A currency that is the official currency of a country cannot be deleted.
    /// </remarks>
    /// <param name="id">The identifier of the currency.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The currency was deleted.</returns>
    [HttpDelete("{id}")]
    [Description("Eliminar una moneda")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteCurrency(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteCurrencyCommand(id), cancellationToken);

        return NoContent();
    }
}