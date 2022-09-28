using ReportService.Core.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportService.Core.Repository.Base
{
    
    public interface IEnergyByLocationIDRepository : IRepository<EnergyUsedBOForChartResponse>
    {
        Task<EnergyUsedBOForChartResponse> GetEnergyByLocationID(List<int> Location, string Duration, string chargeBoxId);
    }
}
