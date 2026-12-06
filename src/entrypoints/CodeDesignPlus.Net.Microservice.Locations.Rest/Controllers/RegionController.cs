using System.ComponentModel;
using Microsoft.AspNetCore.Authorization;
using CodeDesignPlus.Net.Core.Abstractions.Models.Pager;
using CodeDesignPlus.Net.Microservice.Locations.Application.Region.DataTransferObjects;

namespace CodeDesignPlus.Net.Microservice.Locations.Rest.Controllers;

/// <summary>
/// Regions: the continents of the world and their subregions, used to group the countries.
/// </summary>
/// <remarks>
/// Reading the catalog needs no token; changing it needs one.
/// </remarks>
/// <param name="mediator">Mediator instance for sending commands and queries.</param>
/// <param name="mapper">Mapper instance for mapping between DTOs and commands/queries.</param>
[Route("api/[controller]")]
[ApiController]
[Description("Regiones")]
public class RegionController(IMediator mediator, IMapper mapper) : ControllerBase
{
    /// <summary>
    /// Lists the regions
    /// </summary>
    /// <remarks>
    /// Filter, sort and page with the query parameters. For example, the active regions by name: <c>filters=IsActive=true&amp;orderBy=Name</c>.
    /// </remarks>
    /// <param name="criteria">Filters, order and paging.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A page of regions.</returns>
    [HttpGet]
    [Description("Consultar las regiones")]
    [AllowAnonymous]
    [ProducesResponseType<Pagination<RegionDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRegions([FromQuery] C.Criteria criteria, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAllRegionsQuery(criteria), cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Gets a region
    /// </summary>
    /// <param name="id">The identifier of the region.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The region.</returns>
    [HttpGet("{id}")]
    [Description("Consultar una región por id")]
    [AllowAnonymous]
    [ProducesResponseType<RegionDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRegionById(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRegionByIdQuery(id), cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Creates a region
    /// </summary>
    /// <remarks>
    /// The client generates the identifier, so the request can be sent again safely after a network failure: a second request with the same identifier changes nothing.
    /// </remarks>
    /// <param name="data">The region.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The region was created.</returns>
    [HttpPost]
    [Description("Crear una región")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> CreateRegion([FromBody] CreateRegionDto data, CancellationToken cancellationToken)
    {
        await mediator.Send(mapper.Map<CreateRegionCommand>(data), cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Updates a region
    /// </summary>
    /// <param name="id">The identifier of the region.</param>
    /// <param name="data">The new data of the region.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The region was updated.</returns>
    [HttpPut("{id}")]
    [Description("Actualizar una región")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateRegion(Guid id, [FromBody] UpdateRegionDto data, CancellationToken cancellationToken)
    {
        data.Id = id;

        await mediator.Send(mapper.Map<UpdateRegionCommand>(data), cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Deletes a region
    /// </summary>
    /// <remarks>
    /// A region that a country belongs to cannot be deleted.
    /// </remarks>
    /// <param name="id">The identifier of the region.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The region was deleted.</returns>
    [HttpDelete("{id}")]
    [Description("Eliminar una región")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteRegion(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteRegionCommand(id), cancellationToken);

        return NoContent();
    }
}