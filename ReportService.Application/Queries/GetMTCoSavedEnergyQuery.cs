using MediatR;
using ReportService.Core.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportService.Application.Queries
{
    public class GetMTCoSavedEnergyQuery : IRequest<List<MTCo2SavedEnergy>>
    {

        public string operatorId { get; set; }
        public string duration { get; set; }
        public List<int> locations { get; set; }
        public GetMTCoSavedEnergyQuery(string duration, List<int> locations, string operatorId)
        {
            this.operatorId = operatorId;
            this.duration = duration;
            this.locations = locations;
        }
    }
}
