using MediatR;
using ReportService.Core.Entities.Charger;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportService.Application.Queries
{
    public class GetAllChargingSessionLenghtQuery : IRequest<ChargingSessionLenghtByLocationForChartResponse>
    {
        public List<int> location { get; set; }
        public string duration { get; set; }
        public string ChargeBoxId { get; set; }

        public GetAllChargingSessionLenghtQuery(List<int> Location, string Duration, string chargeBoxId)
        {
            location = Location;
            duration = Duration;
            ChargeBoxId = chargeBoxId;
        }
    }
}
