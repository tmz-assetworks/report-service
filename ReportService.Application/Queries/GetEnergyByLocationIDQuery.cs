using MediatR;
using ReportService.Core.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportService.Application.Queries
{
    public class GetEnergyByLocationIDQuery : IRequest<EnergyUsedBOForChartResponse>
    {
        public List<int> location { get; set; }
        public string duration { get; set; }
        public string chargeboxId { get; set; }
        public GetEnergyByLocationIDQuery(List<int> Location, string Duration, string ChargeboxId)
        {
            location = Location;
            duration = Duration;
            chargeboxId = ChargeboxId;
        }
    }
}
