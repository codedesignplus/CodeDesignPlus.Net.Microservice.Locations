using CodeDesignPlus.Net.Core.Abstractions.Models.Pager;

namespace CodeDesignPlus.Net.Microservice.Locations.Application.Neighborhood.Queries.FindAllNeighborhoods;

public class FindAllNeighborhoodsQueryHandler(INeighborhoodRepository repository, IMapper mapper) : IQueryHandler<FindAllNeighborhoodsQuery, Pagination<NeighborhoodDto>>
{
    public async ValueTask<Pagination<NeighborhoodDto>> Handle(FindAllNeighborhoodsQuery request, CancellationToken cancellationToken)
    {
        ApplicationGuard.IsNull(request, Errors.InvalidRequest);

        if(string.IsNullOrEmpty(request.Criteria.Filters) || !request.Criteria.Filters.Contains(nameof(NeighborhoodDto.IdLocality), StringComparison.OrdinalIgnoreCase))
            return new Pagination<NeighborhoodDto>([], 0, 0, 0);

        var neighborhoods = await repository.MatchingAsync<NeighborhoodAggregate>(request.Criteria, cancellationToken);

        return mapper.Map<Pagination<NeighborhoodDto>>(neighborhoods);
    }
}
