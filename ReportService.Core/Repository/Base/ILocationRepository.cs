using ReportService.Core.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportService.Core.Repository.Base
{
    public interface ILocationRepository
    {
        Task<List<long>> GetAllLocationIdByObjectId();
        Task<LevelIIntervalDuration> GetAllLevelIIntervalDuration(string duration);
    }
}
