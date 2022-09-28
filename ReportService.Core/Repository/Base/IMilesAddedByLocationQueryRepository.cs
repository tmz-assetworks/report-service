using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ReportService.Core.Response.MilesAddedByLocation;

namespace ReportService.Core.Repository.Base
{
    public interface IMilesAddedByLocationQueryRepository : IRepository<MilesAddedByLocationChartResponse>
    {
        Task<MilesAddedByLocationChartResponse> GetMilesAddedByLocation(List<int> location, string duration, string chargeBoxId);
    }
}
