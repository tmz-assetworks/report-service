using MediatR;
using ReportService.Core.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportService.Application.Queries
{
    public class GetUpcomingSessionsByLocationIDQuery : IRequest<UpcomingSessionBOForChartResponse>
    {
        public List<int> location { get; set; }      
        public string opratorid { get; set; }
        public GetUpcomingSessionsByLocationIDQuery(List<int> Location, string Opratorid)
        {
            location = Location;
            opratorid = Opratorid;
        }
    }
}
