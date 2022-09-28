using Newtonsoft.Json;

using ReportService.Core.Entities.Charger;
using ReportService.Core.Response;
using ReportService.Helper;
using ReportService.Infrastructure.Repositories.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ReportService.Core.Repository.Base;
using ReportService.Core.Entities;
using Microsoft.Extensions.Configuration;
using static ReportService.Infrastructure.EnumData.ColorsEnum;
using ReportService.Infrastructure.Helper;

namespace ReportService.Infrastructure.Repositories
{
    public class MTCoSavedEnergyRepository : OcppRepository<MT_CO2SavedResponse>, IMTCoSavedEnergyRepository
    {
        private readonly double perkwtRate = 0;
        private readonly double gasolineInKiloWatt = 0;
        private readonly double lbsofCO2emitted = 0;
        private readonly IConfiguration _configuration;
        public MTCoSavedEnergyRepository(DBContext.dbContext dbContext, IConfiguration configuration, TokenBase token) : base(dbContext, token)
        {
            this._configuration = configuration;
            gasolineInKiloWatt = (double)Convert.ToDouble(this._configuration.GetSection("GasolineIoKiloWatt").GetSection("GallongasolineKiloWatt").Value);
            lbsofCO2emitted = (double)Convert.ToDouble(this._configuration.GetSection("GasolineIoKiloWatt").GetSection("lbsofCO2emitted").Value);
            perkwtRate = (double)Convert.ToDouble(this._configuration.GetSection("EneryRatePerKg").GetSection("perkwtRate").Value);
        }

        public async Task<List<MTCo2SavedEnergy>> GetMTCo2SavedEnergy(string duration, List<int> locations, string operatorId)
        {
            DispenserByLocationIdResponse dispenserByLocationIdResponse = new DispenserByLocationIdResponse();
            if (string.IsNullOrEmpty(duration) || duration.ToLower() == "string")
                duration = "1";
            string callingMethoddispenser = APIConstant.GetDispenserByLocations;

            string dd = JsonConvert.SerializeObject(new LocationOpratorRequest()
            {
                OperatorId = "",
                LocationIds = locations
            });
            StringContent httpContent = new StringContent(dd, Encoding.UTF8, "application/json");

            HttpResponseMessage responsedispenser = await Helpers.Helper.GetCallAssetWithBodyAuthAPIAsync(callingMethoddispenser, httpContent, _token.acces_token);

            var DispenserByLocation = await responsedispenser.Content.ReadAsStringAsync();

            dispenserByLocationIdResponse = JsonConvert.DeserializeObject<DispenserByLocationIdResponse>(DispenserByLocation);

            List<MTCo2SavedEnergy> mTCo2SavedEnergyData = new List<MTCo2SavedEnergy>();
            TimeSpan interval = new TimeSpan(4, 0, 0);
            string laveltype = "time";
            if (duration == "7")
            {
                duration = "6";
                interval = new TimeSpan(24, 0, 0);
                laveltype = "day";
            }
            else
            if (duration == "30")
            {
                duration = "28";
                interval = new TimeSpan(24 * 7, 0, 0);
                laveltype = "date";
            }
            else
            if (duration == "90")
            {
                interval = new TimeSpan(24, 0, 0);
                laveltype = "month";
            }
            mTCo2SavedEnergyData = (
                                    from s in _dbContext.ChargingSessions.ToList()
                                        where s.StartTime >= DateTime.Now.AddDays(-Convert.ToInt32(duration)) && s.StartTime <= DateTime.Now
                                    join c in dispenserByLocationIdResponse.data.ToList<DispenserByLocation>()
                                    on s.ChargerId equals c.DispenserId

                                    select new MTCo2SavedEnergy
                                    {

                                        value = (double)((s.EndMeterValue <= 0 ? 0 : s.EndMeterValue - (s.StartMeterValue <= 0 ? 0 : s.StartMeterValue))),  // / gasolineInKiloWatt) * lbsofCO2emitted,
                                        svalue = (s.StartTime.HasValue == true ?
                                                     laveltype == "time" ? (new DateTime((s.StartTime.Value.Ticks / interval.Ticks) * interval.Ticks)).ToString("HH") :
                                                     laveltype == "day" ? (new DateTime((s.StartTime.Value.Ticks / interval.Ticks) * interval.Ticks)).ToString("MMdd") :
                                                     laveltype == "date" ? (new DateTime((s.StartTime.Value.Ticks / interval.Ticks) * interval.Ticks)).ToString("MMdd") :
                                                     (new DateTime((s.StartTime.Value.Ticks / interval.Ticks) * interval.Ticks)).ToString("MM") : ""),
                                        times = (s.StartTime.HasValue == true ?
                                                     laveltype == "time" ? (new DateTime((s.StartTime.Value.Ticks / interval.Ticks) * interval.Ticks)).ToString("HH") :
                                                     laveltype == "day" ? (new DateTime((s.StartTime.Value.Ticks / interval.Ticks) * interval.Ticks)).ToString("dddd") :
                                                     laveltype == "date" ? (new DateTime((s.StartTime.Value.Ticks / interval.Ticks) * interval.Ticks)).ToString("dd-MM-yyyy") :
                                                     (new DateTime((s.StartTime.Value.Ticks / interval.Ticks) * interval.Ticks)).ToString("MMMM") : ""),
                                    }).ToList<MTCo2SavedEnergy>();
            List<MTCo2SavedEnergy> finalResult = null;
            finalResult = mTCo2SavedEnergyData
                 .GroupBy(x => new { x.times })
                .Select(y => new MTCo2SavedEnergy()
                {
                    svalue = y.Max(f => f.svalue),
                    times = y.Key.times.Length >= 2 ? y.Key.times : "0" + y.Key.times,
                    value = Math.Round(((y.Sum(t => t.value))/gasolineInKiloWatt * lbsofCO2emitted), 2),
                }
                ).OrderBy(t => (t.svalue)).Where(e => e.value > 0).ToList<MTCo2SavedEnergy>();
            return finalResult;
        }
    }
}
