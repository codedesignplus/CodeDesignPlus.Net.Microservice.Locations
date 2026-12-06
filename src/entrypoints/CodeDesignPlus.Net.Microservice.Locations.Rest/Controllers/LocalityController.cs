using System.ComponentModel;
using Microsoft.AspNetCore.Authorization;
using CodeDesignPlus.Net.Core.Abstractions.Models.Pager;
using CodeDesignPlus.Net.Microservice.Locations.Application.Locality.DataTransferObjects;

namespace CodeDesignPlus.Net.Microservice.Locations.Rest.Controllers;

/// <summary>
/// Localities: the subdivisions of a city, such as the comunas of Cali or the localidades of Bogotá.
/// </summary>
/// <remarks>
/// Reading the catalog needs no token; changing it needs one.
/// </remarks>
/// <param name="mediator">Mediator instance for sending commands and queries.</param>
/// <param name="mapper">Mapper instance for mapping between DTOs and commands/queries.</param>
[Route("api/[controller]")]
[ApiController]
[Description("Localidades")]
public class LocalityController(IMediator mediator, IMapper mapper) : ControllerBase
{
    /// <summary>
    /// Lists the localities
    /// </summary>
    /// <remarks>
    /// Filter, sort and page with the query parameters. The list always needs the city: without the filter <c>IdCity</c> it comes back empty. For example, the comunas of Cali: <c>filters=IdCity=c333a94c-2431-43b0-b592-978b368ed1b0&amp;orderBy=Name</c>.
    /// </remarks>
    /// <param name="criteria">Filters, order and paging.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A page of localities.</returns>
    [HttpGet]
    [Description("Consultar las localidades")]
    [AllowAnonymous]
    [ProducesResponseType<Pagination<LocalityDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLocalities([FromQuery] C.Criteria criteria, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new FindAllLocalitiesQuery(criteria), cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Gets a locality
    /// </summary>
    /// <param name="id">The identifier of the locality.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The locality.</returns>
    [HttpGet("{id}")]
    [Description("Consultar una localidad por id")]
    [AllowAnonymous]
    [ProducesResponseType<LocalityDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLocalityById(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new FindLocalityByIdQuery(id), cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Creates a locality
    /// </summary>
    /// <remarks>
    /// The city must exist. The locality is created active. The client generates the identifier, so the request can be sent again safely after a network failure: a second request with the same identifier changes nothing.
    /// </remarks>
    /// <param name="data">The locality.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The locality was created.</returns>
    [HttpPost]
    [Description("Crear una localidad")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> CreateLocality([FromBody] CreateLocalityDto data, CancellationToken cancellationToken)
    {
        await mediator.Send(mapper.Map<CreateLocalityCommand>(data), cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Updates a locality
    /// </summary>
    /// <remarks>
    /// The city must exist.
    /// </remarks>
    /// <param name="id">The identifier of the locality.</param>
    /// <param name="data">The new data of the locality.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The locality was updated.</returns>
    [HttpPut("{id}")]
    [Description("Actualizar una localidad")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateLocality(Guid id, [FromBody] UpdateLocalityDto data, CancellationToken cancellationToken)
    {
        data.Id = id;

        await mediator.Send(mapper.Map<UpdateLocalityCommand>(data), cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Deletes a locality
    /// </summary>
    /// <remarks>
    /// A locality that has neighborhoods cannot be deleted.
    /// </remarks>
    /// <param name="id">The identifier of the locality.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The locality was deleted.</returns>
    [HttpDelete("{id}")]
    [Description("Eliminar una localidad")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteLocality(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteLocalityCommand(id), cancellationToken);

        return NoContent();
    }
}