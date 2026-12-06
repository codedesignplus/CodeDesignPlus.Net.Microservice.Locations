using System.ComponentModel;
using Microsoft.AspNetCore.Authorization;
using CodeDesignPlus.Net.Core.Abstractions.Models.Pager;
using CodeDesignPlus.Net.Microservice.Locations.Application.Country.DataTransferObjects;

namespace CodeDesignPlus.Net.Microservice.Locations.Rest.Controllers;

/// <summary>
/// Countries: the catalog of countries, with their ISO 3166-1 codes, dialing prefix, official currency and main time zone. It is the top of the location hierarchy: country, state, city, locality and neighborhood.
/// </summary>
/// <remarks>
/// Reading the catalog needs no token; changing it needs one.
/// </remarks>
/// <param name="mediator">Mediator instance for sending commands and queries.</param>
/// <param name="mapper">Mapper instance for mapping between DTOs and commands/queries.</param>
[Route("api/[controller]")]
[ApiController]
[Description("Países")]
public class CountryController(IMediator mediator, IMapper mapper) : ControllerBase
{
    /// <summary>
    /// Lists the countries
    /// </summary>
    /// <remarks>
    /// Filter, sort and page with the query parameters. For example, the active countries by name: <c>filters=IsActive=true&amp;orderBy=Name</c>.
    /// </remarks>
    /// <param name="criteria">Filters, order and paging.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A page of countries.</returns>
    [HttpGet]
    [Description("Consultar los países")]
    [AllowAnonymous]
    [ProducesResponseType<Pagination<CountryDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCountries([FromQuery] C.Criteria criteria, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAllCountryQuery(criteria), cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Gets a country
    /// </summary>
    /// <param name="id">The identifier of the country.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The country.</returns>
    [HttpGet("{id}")]
    [Description("Consultar un país por id")]
    [AllowAnonymous]
    [ProducesResponseType<CountryDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCountryById(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCountryByIdQuery(id), cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Creates a country
    /// </summary>
    /// <remarks>
    /// The official currency must exist. The client generates the identifier, so the request can be sent again safely after a network failure: a second request with the same identifier changes nothing.
    /// </remarks>
    /// <param name="data">The country.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The country was created.</returns>
    [HttpPost]
    [Description("Crear un país")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> CreateCountry([FromBody] CreateCountryDto data, CancellationToken cancellationToken)
    {
        await mediator.Send(mapper.Map<CreateCountryCommand>(data), cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Updates a country
    /// </summary>
    /// <remarks>
    /// The official currency must exist.
    /// </remarks>
    /// <param name="id">The identifier of the country.</param>
    /// <param name="data">The new data of the country.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The country was updated.</returns>
    [HttpPut("{id}")]
    [Description("Actualizar un país")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateCountry(Guid id, [FromBody] UpdateCountryDto data, CancellationToken cancellationToken)
    {
        data.Id = id;

        await mediator.Send(mapper.Map<UpdateCountryCommand>(data), cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Deletes a country
    /// </summary>
    /// <remarks>
    /// A country that has states cannot be deleted.
    /// </remarks>
    /// <param name="id">The identifier of the country.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The country was deleted.</returns>
    [HttpDelete("{id}")]
    [Description("Eliminar un país")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteCountry(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteCountryCommand(id), cancellationToken);

        return NoContent();
    }
}