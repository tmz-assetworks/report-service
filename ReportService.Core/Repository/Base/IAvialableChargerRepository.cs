using ReportService.Core.Entities.Charger;
using ReportService.Core.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportService.Core.Repository.Base
{
    public interface IAvialableChargerRepository : IRepository<AvialableChargerResponse>
    {
        Task<AvialableChargerResponse> GetAvialableChargerByMonthDuration(int? lastDurationMonth);
    }
}
