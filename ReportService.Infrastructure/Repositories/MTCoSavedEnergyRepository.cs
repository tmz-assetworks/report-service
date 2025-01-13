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
using ReportService.Infrastructure.Models;

namespace ReportService.Infrastructure.Repositories
{
    public class MTCoSavedEnergyRepository : OcppRepository<MT_CO2SavedResponse>, IMTCoSavedEnergyRepository
    {
        private readonly double perkwtRate = 0;
        private readonly double gasolineInKiloWatt = 0;
        private readonly double lbsofCO2emitted = 0;
        private readonly IConfiguration _configuration;
        TokenBase _tokenBase;
        private readonly ILocationRepository _locationRepository;
        public MTCoSavedEnergyRepository(DBContext.dbContext dbContext, ILocationRepository locationRepository, IConfiguration configuration, TokenBase token) : base(dbContext, token)
        {
            this._configuration = configuration;
            gasolineInKiloWatt = (double)Convert.ToDouble(this._configuration.GetSection("GasolineIoKiloWatt").GetSection("GallongasolineKiloWatt").Value);
            lbsofCO2emitted = (double)Convert.ToDouble(this._configuration.GetSection("GasolineIoKiloWatt").GetSection("lbsofCO2emitted").Value);
            perkwtRate = (double)Convert.ToDouble(this._configuration.GetSection("EneryRatePerKg").GetSection("perkwtRate").Value);
            _tokenBase = token;
            _locationRepository = locationRepository;
        }

        public async Task<List<MTCo2SavedEnergy>> GetMTCo2SavedEnergy(string duration, List<int> locations, string operatorId)
        {
            DispenserByLocationIdResponse dispenserByLocationIdResponse = new DispenserByLocationIdResponse();
            if (string.IsNullOrEmpty(duration) || duration.ToLower() == "string")
                duration = "1";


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
            List<long> locationList = await _locationRepository.GetAllLocationIdByObjectId();
            mTCo2SavedEnergyData = (
                                    from s in  _dbContext.ChargingSessions.ToList()
                                    where s.StartTime >= DateTime.Now.AddDays(-Convert.ToInt32(duration)) && s.StartTime <= DateTime.Now
                                    join charger in _dbContext.Charger on s.ChargerId equals charger.Id
                                    join location in locations.Count > 0 ? _dbContext.Locations.Where(x => locations.Contains((int)(x.Id)) && locationList.Contains(x.Id)) : _dbContext.Locations.Where(x => locationList.Contains(x.Id)) on charger.LocationId equals location.Id
                                    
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
            if (mTCo2SavedEnergyData.Count <= 0)
            {
                finalResult = getstatus(duration);

            }
            else
            {
                finalResult = mTCo2SavedEnergyData
                     .GroupBy(x => new { x.times })
                    .Select(y => new MTCo2SavedEnergy()
                    {
                        svalue = y.Max(f => f.svalue),
                        times = y.Key.times.Length >= 2 ? y.Key.times : "0" + y.Key.times,
                        value = Math.Round(((y.Sum(t => t.value)) / gasolineInKiloWatt * lbsofCO2emitted)/1000, 2)
                    }
                    ).OrderBy(t => (t.svalue)).Where(e => e.value > 0).ToList<MTCo2SavedEnergy>();
            }
            return finalResult;
        }
        public List<MTCo2SavedEnergy> getstatus(string duration)
        {
            List<MTCo2SavedEnergy> chargingSessionByLocationBOs = new List<MTCo2SavedEnergy>();

            string laveltype = "time";
            TimeSpan interval = new TimeSpan(4, 0, 0);
            if (duration == "1")
            {
                duration = "1";
                interval = new TimeSpan(4, 0, 0);
                chargingSessionByLocationBOs.Add(new MTCo2SavedEnergy() { times = "04", svalue = "04", value = 0 });


            }
            if (duration == "6")
            {
                duration = "6";
                interval = new TimeSpan(24, 0, 0);
                laveltype = "day";

                chargingSessionByLocationBOs.Add(new MTCo2SavedEnergy() { times = DateTime.Now.AddDays(-1).ToString("dddd"), value = 0, svalue = (new DateTime((DateTime.Now.AddDays(-1).Ticks / interval.Ticks) * interval.Ticks)).ToString("MMdd") });
                chargingSessionByLocationBOs.Add(new MTCo2SavedEnergy() { times = DateTime.Now.AddDays(-2).ToString("dddd"), value = 0, svalue = (new DateTime((DateTime.Now.AddDays(-2).Ticks / interval.Ticks) * interval.Ticks)).ToString("MMdd") });
                chargingSessionByLocationBOs.Add(new MTCo2SavedEnergy() { times = DateTime.Now.AddDays(-3).ToString("dddd"), value = 0, svalue = (new DateTime((DateTime.Now.AddDays(-3).Ticks / interval.Ticks) * interval.Ticks)).ToString("MMdd") });
                chargingSessionByLocationBOs.Add(new MTCo2SavedEnergy() { times = DateTime.Now.AddDays(-4).ToString("dddd"), value = 0, svalue = (new DateTime((DateTime.Now.AddDays(-4).Ticks / interval.Ticks) * interval.Ticks)).ToString("MMdd") });

            }
            else
            if (duration == "28")
            {

                interval = new TimeSpan(24 * 7, 0, 0);
                laveltype = "date";

                chargingSessionByLocationBOs.Add(new MTCo2SavedEnergy() { times = DateTime.Now.AddDays(-6).ToString("dd-MM-yyyy"), value = 0, svalue = (new DateTime((DateTime.Now.AddDays(-6).Ticks / interval.Ticks) * interval.Ticks)).ToString("MMdd") });
                chargingSessionByLocationBOs.Add(new MTCo2SavedEnergy() { times = DateTime.Now.AddDays(-12).ToString("dd-MM-yyyy"), value = 0, svalue = (new DateTime((DateTime.Now.AddDays(-12).Ticks / interval.Ticks) * interval.Ticks)).ToString("MMdd") });
                chargingSessionByLocationBOs.Add(new MTCo2SavedEnergy() { times = DateTime.Now.AddDays(-18).ToString("dd-MM-yyyy"), value = 0, svalue = (new DateTime((DateTime.Now.AddDays(-18).Ticks / interval.Ticks) * interval.Ticks)).ToString("MMdd") });
                chargingSessionByLocationBOs.Add(new MTCo2SavedEnergy() { times = DateTime.Now.AddDays(-24).ToString("dd-MM-yyyy"), value = 0, svalue = (new DateTime((DateTime.Now.AddDays(-24).Ticks / interval.Ticks) * interval.Ticks)).ToString("MMdd") });
            }
            else
            if (duration == "90")
            {
                interval = new TimeSpan(24, 0, 0);
                laveltype = "month";
                chargingSessionByLocationBOs.Add(new MTCo2SavedEnergy() { times = DateTime.Now.AddMonths(-1).ToString("MMMM"), value = 0, svalue = (new DateTime((DateTime.Now.AddMonths(-1).Ticks / interval.Ticks) * interval.Ticks)).ToString("MM") });
                chargingSessionByLocationBOs.Add(new MTCo2SavedEnergy() { times = DateTime.Now.AddMonths(-2).ToString("MMMM"), value = 0, svalue = (new DateTime((DateTime.Now.AddMonths(-2).Ticks / interval.Ticks) * interval.Ticks)).ToString("MM") });
                chargingSessionByLocationBOs.Add(new MTCo2SavedEnergy() { times = DateTime.Now.AddMonths(-3).ToString("MMMM"), value = 0, svalue = (new DateTime((DateTime.Now.AddMonths(-3).Ticks / interval.Ticks) * interval.Ticks)).ToString("MM") });
                chargingSessionByLocationBOs.Add(new MTCo2SavedEnergy() { times = DateTime.Now.AddMonths(-4).ToString("MMMM"), value = 0, svalue = (new DateTime((DateTime.Now.AddMonths(-4).Ticks / interval.Ticks) * interval.Ticks)).ToString("MM") });


            }
            return chargingSessionByLocationBOs;

        }
    }
}
