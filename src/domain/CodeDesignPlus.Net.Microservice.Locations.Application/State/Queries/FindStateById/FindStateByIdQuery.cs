namespace CodeDesignPlus.Net.Microservice.Locations.Application.State.Queries.FindStateById;

public record FindStateByIdQuery(Guid Id) : IQuery<StateDto>;

public class Validator : AbstractValidator<FindStateByIdQuery>
{
    public Validator()
    {
        RuleFor(x => x.Id).NotEmpty().NotNull();
    }
}