using ReportService.Core.Entities.Charger;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportService.Core.Repository.Base
{
    public interface IChargerSessionLenghtRepository : IRepository<ChargingSessionLenghtByLocationForChartResponse>
    {
        Task<ChargingSessionLenghtByLocationForChartResponse> GetChargerSessionLenght(List<int> location, string duration, string ChargeBoxId);
    }
}
