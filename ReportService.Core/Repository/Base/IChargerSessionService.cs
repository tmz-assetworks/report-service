
using ReportService.Core.Entities.Charger;
using ReportService.Core.Repository.Base;

namespace ReportService.Core.Repositories
{

    public interface IChargerSessionRepository : IRepository<ChargingSessionByLocationForChartResponse>
    {
        //custom operations here
        Task<ChargingSessionByLocationForChartResponse> GetChargerSession(List<int> location, string duration, string ChargeBoxId);
        
    }
  
}
