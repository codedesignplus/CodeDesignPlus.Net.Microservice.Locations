using System.ComponentModel;
using Microsoft.AspNetCore.Authorization;
using CodeDesignPlus.Net.Core.Abstractions.Models.Pager;
using CodeDesignPlus.Net.Microservice.Locations.Application.Neighborhood.DataTransferObjects;

namespace CodeDesignPlus.Net.Microservice.Locations.Rest.Controllers;

/// <summary>
/// Neighborhoods: the neighborhoods of a locality, the last level of the location hierarchy.
/// </summary>
/// <remarks>
/// Reading the catalog needs no token; changing it needs one.
/// </remarks>
/// <param name="mediator">Mediator instance for sending commands and queries.</param>
/// <param name="mapper">Mapper instance for mapping between DTOs and commands/queries.</param>
[Route("api/[controller]")]
[ApiController]
[Description("Barrios")]
public class NeighborhoodController(IMediator mediator, IMapper mapper) : ControllerBase
{
    /// <summary>
    /// Lists the neighborhoods
    /// </summary>
    /// <remarks>
    /// Filter, sort and page with the query parameters. The list always needs the locality: without the filter <c>IdLocality</c> it comes back empty. For example, the neighborhoods of the Comuna 2 of Cali: <c>filters=IdLocality=510469d8-c962-4fde-a5fe-b048f4ad801e&amp;orderBy=Name</c>.
    /// </remarks>
    /// <param name="criteria">Filters, order and paging.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A page of neighborhoods.</returns>
    [HttpGet]
    [Description("Consultar los barrios")]
    [AllowAnonymous]
    [ProducesResponseType<Pagination<NeighborhoodDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetNeighborhoods([FromQuery] C.Criteria criteria, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new FindAllNeighborhoodsQuery(criteria), cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Gets a neighborhood
    /// </summary>
    /// <param name="id">The identifier of the neighborhood.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The neighborhood.</returns>
    [HttpGet("{id}")]
    [Description("Consultar un barrio por id")]
    [AllowAnonymous]
    [ProducesResponseType<NeighborhoodDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetNeighborhoodById(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new FindNeighborhoodByIdQuery(id), cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Creates a neighborhood
    /// </summary>
    /// <remarks>
    /// The locality must exist. The neighborhood is created active. The client generates the identifier, so the request can be sent again safely after a network failure: a second request with the same identifier changes nothing.
    /// </remarks>
    /// <param name="data">The neighborhood.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The neighborhood was created.</returns>
    [HttpPost]
    [Description("Crear un barrio")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> CreateNeighborhood([FromBody] CreateNeighborhoodDto data, CancellationToken cancellationToken)
    {
        await mediator.Send(mapper.Map<CreateNeighborhoodCommand>(data), cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Updates a neighborhood
    /// </summary>
    /// <remarks>
    /// The locality must exist.
    /// </remarks>
    /// <param name="id">The identifier of the neighborhood.</param>
    /// <param name="data">The new data of the neighborhood.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The neighborhood was updated.</returns>
    [HttpPut("{id}")]
    [Description("Actualizar un barrio")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateNeighborhood(Guid id, [FromBody] UpdateNeighborhoodDto data, CancellationToken cancellationToken)
    {
        data.Id = id;

        await mediator.Send(mapper.Map<UpdateNeighborhoodCommand>(data), cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Deletes a neighborhood
    /// </summary>
    /// <param name="id">The identifier of the neighborhood.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The neighborhood was deleted.</returns>
    [HttpDelete("{id}")]
    [Description("Eliminar un barrio")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteNeighborhood(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteNeighborhoodCommand(id), cancellationToken);

        return NoContent();
    }
}