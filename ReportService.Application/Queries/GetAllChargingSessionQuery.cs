
using MediatR;
using ReportService.Core.Entities.Charger;

namespace ReportService.Application.Queries
{
    public class GetAllChargingSessionQuery : IRequest<ChargingSessionByLocationForChartResponse>
    {
        public List<int> location { get; set; }
        public string duration { get; set; }
        public string ChargeBoxId { get; set; }

        public GetAllChargingSessionQuery(List<int> Location, string Duration, string chargeBoxId)
        {
            location = Location;
            duration = Duration;
            ChargeBoxId = chargeBoxId;
        }
    }
}