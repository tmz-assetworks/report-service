using Microsoft.Extensions.Configuration;
using ReportService.Core.Repository.Base;
using ReportService.Core.Response;
using ReportService.Infrastructure.Helper;
using ReportService.Infrastructure.Repositories.Repository;

namespace ReportService.Infrastructure.Repositories
{
    public class MTCoSavedEnergyRepository : OcppRepository<MT_CO2SavedResponse>, IMTCoSavedEnergyRepository
    {
        private readonly double perkwtRate = 0;
        private readonly double gasolineInKiloWatt = 0;
        private readonly double lbsofCO2emitted = 0;
        private readonly IConfiguration _configuration;
        private readonly ILocationRepository _locationRepository;
        public MTCoSavedEnergyRepository(DBContext.dbContext dbContext, ILocationRepository locationRepository, IConfiguration configuration, TokenBase token) : base(dbContext, token)
        {
            this._configuration = configuration;
            gasolineInKiloWatt = (double)Convert.ToDouble(this._configuration.GetSection("GasolineIoKiloWatt").GetSection("GallongasolineKiloWatt").Value);
            lbsofCO2emitted = (double)Convert.ToDouble(this._configuration.GetSection("GasolineIoKiloWatt").GetSection("lbsofCO2emitted").Value);
            perkwtRate = (double)Convert.ToDouble(this._configuration.GetSection("EneryRatePerKg").GetSection("perkwtRate").Value);
            _locationRepository = locationRepository;
        }

        public async Task<List<MTCo2SavedEnergy>> GetMTCo2SavedEnergy(string duration, List<int> locations, string operatorId)
        {
            DispenserByLocationIdResponse dispenserByLocationIdResponse = new DispenserByLocationIdResponse();
            if (string.IsNullOrEmpty(duration) || duration.ToLower() == "string")
                duration = "1";
            List<MTCo2SavedEnergy> mTCo2SavedEnergyData = new List<MTCo2SavedEnergy>();
            
            LevelIIntervalDuration Mtobj = await _locationRepository.GetAllLevelIIntervalDuration(duration);
            duration = Mtobj?.duration ?? "1";
            TimeSpan interval = Mtobj?.interval ?? TimeSpan.Zero;
            string laveltype = Mtobj?.laveltype ?? string.Empty;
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
                                    }).ToList();
            List<MTCo2SavedEnergy>? finalResult = null;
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
                    ).OrderBy(t => (t.svalue)).Where(e => e.value > 0).ToList();
            }
            return finalResult;
        }
        public List<MTCo2SavedEnergy> getstatus(string duration)
        {
            var chargingSessionByLocationBOs = new List<MTCo2SavedEnergy>();
            string laveltype = "time";
            TimeSpan interval = new TimeSpan(4, 0, 0);
            var now = DateTime.UtcNow; 
            if (duration == "1")
            {
                interval = new TimeSpan(4, 0, 0);
                chargingSessionByLocationBOs.Add(new MTCo2SavedEnergy()
                {
                    times = "04",
                    svalue = "04",
                    value = 0
                });
            }
            else if (duration == "6")
            {
                interval = new TimeSpan(24, 0, 0);
                laveltype = "day";
                for (int i = 1; i <= 4; i++)
                {
                    var date = now.AddDays(-i);
                    var aligned = new DateTime( (date.Ticks / interval.Ticks) * interval.Ticks, DateTimeKind.Utc);
                    chargingSessionByLocationBOs.Add(new MTCo2SavedEnergy()
                    {
                        times = date.ToString("dddd"),
                        value = 0,
                        svalue = aligned.ToString("MMdd")
                    });
                }
            }
            else if (duration == "28")
            {
                interval = new TimeSpan(24 * 7, 0, 0);
                laveltype = "date";
                int[] days = { 6, 12, 18, 24 };
                foreach (var d in days)
                {
                    var date = now.AddDays(-d);
                    var aligned = new DateTime( (date.Ticks / interval.Ticks) * interval.Ticks, DateTimeKind.Utc);
                    chargingSessionByLocationBOs.Add(new MTCo2SavedEnergy()
                    {
                        times = date.ToString("dd-MM-yyyy"),
                        value = 0,
                        svalue = aligned.ToString("MMdd")
                    });
                }
            }
            else if (duration == "90")
            {
                interval = new TimeSpan(24, 0, 0);
                laveltype = "month";
                for (int i = 1; i <= 4; i++)
                {
                    var date = now.AddMonths(-i);
                    var aligned = new DateTime( (date.Ticks / interval.Ticks) * interval.Ticks, DateTimeKind.Utc);
                    chargingSessionByLocationBOs.Add(new MTCo2SavedEnergy()
                    {
                        times = date.ToString("MMMM"),
                        value = 0,
                        svalue = aligned.ToString("MM")
                    });
                }
            }
            return chargingSessionByLocationBOs;
        }
    }
}
