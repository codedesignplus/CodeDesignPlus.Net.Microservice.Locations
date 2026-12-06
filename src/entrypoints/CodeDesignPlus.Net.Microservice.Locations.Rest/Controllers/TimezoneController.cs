using System.ComponentModel;
using Microsoft.AspNetCore.Authorization;
using CodeDesignPlus.Net.Core.Abstractions.Models.Pager;
using CodeDesignPlus.Net.Microservice.Locations.Application.Timezone.DataTransferObjects;

namespace CodeDesignPlus.Net.Microservice.Locations.Rest.Controllers;

/// <summary>
/// Time zones: the IANA time zones, with their UTC offsets and location. Countries and cities refer to them by name.
/// </summary>
/// <remarks>
/// Reading the catalog needs no token; changing it needs one.
/// </remarks>
/// <param name="mediator">Mediator instance for sending commands and queries.</param>
/// <param name="mapper">Mapper instance for mapping between DTOs and commands/queries.</param>
[Route("api/[controller]")]
[ApiController]
[Description("Zonas horarias")]
public class TimezoneController(IMediator mediator, IMapper mapper) : ControllerBase
{
    /// <summary>
    /// Lists the time zones
    /// </summary>
    /// <remarks>
    /// Filter, sort and page with the query parameters. For example, the time zone of Colombia: <c>filters=Name=America/Bogota</c>.
    /// </remarks>
    /// <param name="criteria">Filters, order and paging.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A page of time zones.</returns>
    [HttpGet]
    [Description("Consultar las zonas horarias")]
    [AllowAnonymous]
    [ProducesResponseType<Pagination<TimezoneDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTimezones([FromQuery] C.Criteria criteria, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new FindAllTimezonesQuery(criteria), cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Gets a time zone
    /// </summary>
    /// <param name="id">The identifier of the time zone.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The time zone.</returns>
    [HttpGet("{id}")]
    [Description("Consultar una zona horaria por id")]
    [AllowAnonymous]
    [ProducesResponseType<TimezoneDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTimezoneById(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new FindTimezoneByIdQuery(id), cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Creates a time zone
    /// </summary>
    /// <remarks>
    /// The client generates the identifier, so the request can be sent again safely after a network failure: a second request with the same identifier changes nothing.
    /// </remarks>
    /// <param name="data">The time zone.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The time zone was created.</returns>
    [HttpPost]
    [Description("Crear una zona horaria")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> CreateTimezone([FromBody] CreateTimezoneDto data, CancellationToken cancellationToken)
    {
        await mediator.Send(mapper.Map<CreateTimezoneCommand>(data), cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Updates a time zone
    /// </summary>
    /// <param name="id">The identifier of the time zone.</param>
    /// <param name="data">The new data of the time zone.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The time zone was updated.</returns>
    [HttpPut("{id}")]
    [Description("Actualizar una zona horaria")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateTimezone(Guid id, [FromBody] UpdateTimezoneDto data, CancellationToken cancellationToken)
    {
        data.Id = id;

        await mediator.Send(mapper.Map<UpdateTimezoneCommand>(data), cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Deletes a time zone
    /// </summary>
    /// <remarks>
    /// A time zone that a country or a city uses cannot be deleted.
    /// </remarks>
    /// <param name="id">The identifier of the time zone.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The time zone was deleted.</returns>
    [HttpDelete("{id}")]
    [Description("Eliminar una zona horaria")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteTimezone(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteTimezoneCommand(id), cancellationToken);

        return NoContent();
    }
}