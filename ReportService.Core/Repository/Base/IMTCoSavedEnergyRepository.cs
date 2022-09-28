
using ReportService.Core.Entities.Charger;
using ReportService.Core.Repository.Base;
using ReportService.Core.Response;

namespace ReportService.Core.Repository.Base
{

    public interface IMTCoSavedEnergyRepository : IEnergyRepository<MTCo2SavedEnergy>
    {
         Task<List<MTCo2SavedEnergy>> GetMTCo2SavedEnergy(string duration , List<int> locations, string operatorId);        
    }  
}
