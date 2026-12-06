using System.ComponentModel;
using Microsoft.AspNetCore.Authorization;
using CodeDesignPlus.Net.Core.Abstractions.Models.Pager;
using CodeDesignPlus.Net.Microservice.Locations.Application.State.DataTransferObjects;

namespace CodeDesignPlus.Net.Microservice.Locations.Rest.Controllers;

/// <summary>
/// States: the first-level divisions of a country, the departments in Colombia.
/// </summary>
/// <remarks>
/// Reading the catalog needs no token; changing it needs one.
/// </remarks>
/// <param name="mediator">Mediator instance for sending commands and queries.</param>
/// <param name="mapper">Mapper instance for mapping between DTOs and commands/queries.</param>
[Route("api/[controller]")]
[ApiController]
[Description("Departamentos")]
public class StateController(IMediator mediator, IMapper mapper) : ControllerBase
{
    /// <summary>
    /// Lists the states
    /// </summary>
    /// <remarks>
    /// Filter, sort and page with the query parameters. The list always needs the country: without the filter <c>IdCountry</c> it comes back empty. For example, the departments of Colombia: <c>filters=IdCountry=69191570-f690-4b95-abcd-3c004fc24d8b&amp;orderBy=Name</c>.
    /// </remarks>
    /// <param name="criteria">Filters, order and paging.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A page of states.</returns>
    [HttpGet]
    [Description("Consultar los departamentos")]
    [AllowAnonymous]
    [ProducesResponseType<Pagination<StateDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStates([FromQuery] C.Criteria criteria, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new FindAllStatesQuery(criteria), cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Gets a state
    /// </summary>
    /// <param name="id">The identifier of the state.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The state.</returns>
    [HttpGet("{id}")]
    [Description("Consultar un departamento por id")]
    [AllowAnonymous]
    [ProducesResponseType<StateDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStateById(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new FindStateByIdQuery(id), cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Creates a state
    /// </summary>
    /// <remarks>
    /// The country must exist. The state is created active. The client generates the identifier, so the request can be sent again safely after a network failure: a second request with the same identifier changes nothing.
    /// </remarks>
    /// <param name="data">The state.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The state was created.</returns>
    [HttpPost]
    [Description("Crear un departamento")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> CreateState([FromBody] CreateStateDto data, CancellationToken cancellationToken)
    {
        await mediator.Send(mapper.Map<CreateStateCommand>(data), cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Updates a state
    /// </summary>
    /// <remarks>
    /// The country must exist.
    /// </remarks>
    /// <param name="id">The identifier of the state.</param>
    /// <param name="data">The new data of the state.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The state was updated.</returns>
    [HttpPut("{id}")]
    [Description("Actualizar un departamento")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateState(Guid id, [FromBody] UpdateStateDto data, CancellationToken cancellationToken)
    {
        data.Id = id;

        await mediator.Send(mapper.Map<UpdateStateCommand>(data), cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Deletes a state
    /// </summary>
    /// <remarks>
    /// A state that has cities cannot be deleted.
    /// </remarks>
    /// <param name="id">The identifier of the state.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The state was deleted.</returns>
    [HttpDelete("{id}")]
    [Description("Eliminar un departamento")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteState(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteStateCommand(id), cancellationToken);

        return NoContent();
    }
}