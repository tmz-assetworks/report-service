using ReportService.Core.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportService.Core.Repository.Base
{
    public interface IUpcomingSessionByLocationIDRepository : IRepository<UpcomingSessionBOForChartResponse>
    {
        Task<UpcomingSessionBOForChartResponse> GetUpcomingSessionByLocationID(List<int> Location, string opratorid);
    }
}
