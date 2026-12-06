using System.ComponentModel;
using Microsoft.AspNetCore.Authorization;
using CodeDesignPlus.Net.Core.Abstractions.Models.Pager;
using CodeDesignPlus.Net.Microservice.Locations.Application.City.DataTransferObjects;

namespace CodeDesignPlus.Net.Microservice.Locations.Rest.Controllers;

/// <summary>
/// Cities: the cities and municipalities of a state, each with its time zone.
/// </summary>
/// <remarks>
/// Reading the catalog needs no token; changing it needs one.
/// </remarks>
/// <param name="mediator">Mediator instance for sending commands and queries.</param>
/// <param name="mapper">Mapper instance for mapping between DTOs and commands/queries.</param>
[Route("api/[controller]")]
[ApiController]
[Description("Ciudades")]
public class CityController(IMediator mediator, IMapper mapper) : ControllerBase
{
    /// <summary>
    /// Lists the cities
    /// </summary>
    /// <remarks>
    /// Filter, sort and page with the query parameters. The list always needs the state: without the filter <c>IdState</c> it comes back empty. For example, the municipalities of Valle del Cauca: <c>filters=IdState=b93c7a8b-23b7-4ece-8304-214086ef9426&amp;orderBy=Name</c>.
    /// </remarks>
    /// <param name="criteria">Filters, order and paging.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A page of cities.</returns>
    [HttpGet]
    [Description("Consultar las ciudades")]
    [AllowAnonymous]
    [ProducesResponseType<Pagination<CityDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCities([FromQuery] C.Criteria criteria, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new FindAllCitiesQuery(criteria), cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Gets a city
    /// </summary>
    /// <param name="id">The identifier of the city.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The city.</returns>
    [HttpGet("{id}")]
    [Description("Consultar una ciudad por id")]
    [AllowAnonymous]
    [ProducesResponseType<CityDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCityById(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new FindCityByIdQuery(id), cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Creates a city
    /// </summary>
    /// <remarks>
    /// The state must exist. The city is created active. The client generates the identifier, so the request can be sent again safely after a network failure: a second request with the same identifier changes nothing.
    /// </remarks>
    /// <param name="data">The city.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The city was created.</returns>
    [HttpPost]
    [Description("Crear una ciudad")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> CreateCity([FromBody] CreateCityDto data, CancellationToken cancellationToken)
    {
        await mediator.Send(mapper.Map<CreateCityCommand>(data), cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Updates a city
    /// </summary>
    /// <remarks>
    /// The state must exist.
    /// </remarks>
    /// <param name="id">The identifier of the city.</param>
    /// <param name="data">The new data of the city.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The city was updated.</returns>
    [HttpPut("{id}")]
    [Description("Actualizar una ciudad")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateCity(Guid id, [FromBody] UpdateCityDto data, CancellationToken cancellationToken)
    {
        data.Id = id;

        await mediator.Send(mapper.Map<UpdateCityCommand>(data), cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Deletes a city
    /// </summary>
    /// <remarks>
    /// A city that has localities cannot be deleted.
    /// </remarks>
    /// <param name="id">The identifier of the city.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The city was deleted.</returns>
    [HttpDelete("{id}")]
    [Description("Eliminar una ciudad")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteCity(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteCityCommand(id), cancellationToken);

        return NoContent();
    }
}