using MediatR;
using ReportService.Core.Response;

namespace ReportService.Application.Queries
{
    public class GetLocationsQuery:IRequest<List<LocationData>>
    {
    }
}
