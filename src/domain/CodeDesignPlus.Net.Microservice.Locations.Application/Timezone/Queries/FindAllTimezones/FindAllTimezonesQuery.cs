using CodeDesignPlus.Net.Core.Abstractions.Models.Pager;

namespace CodeDesignPlus.Net.Microservice.Locations.Application.Timezone.Queries.FindAllTimezones;

public record FindAllTimezonesQuery(C.Criteria Criteria) : IQuery<Pagination<TimezoneDto>>;

