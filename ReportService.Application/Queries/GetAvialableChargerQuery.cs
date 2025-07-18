using MediatR;
using ReportService.Core.Entities.Charger;
using ReportService.Core.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportService.Application.Queries
{
    public class GetAvialableChargerQuery : IRequest<AvialableChargerResponse>
    {
        public int? lastDurationMonth { get; set; }

        public GetAvialableChargerQuery(int? LastDurationMonth)
        {
            lastDurationMonth = LastDurationMonth;
        }
    }
}
