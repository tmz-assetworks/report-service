using Microsoft.Extensions.Configuration;
using ReportService.Core.Repository.Base;
using ReportService.Core.Response;
using ReportService.Infrastructure.Helper;
using ReportService.Infrastructure.Repositories.Repository;
using Serilog;
using static ReportService.Core.Response.MilesAddedByLocation;

namespace ReportService.Infrastructure.Repositories
{
    public class MilesAddedByLocationRepository : OcppRepository<MilesAddedByLocationChartResponse>, IMilesAddedByLocationQueryRepository
    {
        private IConfiguration Configuration;
        private readonly string  fuleeffersiancy="";
        private readonly ILocationRepository _locationRepository;
        public MilesAddedByLocationRepository(IConfiguration iConfig, Infrastructure.DBContext.dbContext dbContext, ILocationRepository locationRepository, TokenBase token) : base(dbContext,token)
        {
            Configuration = iConfig;
            fuleeffersiancy = this.Configuration.GetSection("Variable")["fuleeffersiancy"];
            _locationRepository = locationRepository;
        }        

        async Task<MilesAddedByLocationChartResponse> IMilesAddedByLocationQueryRepository.GetMilesAddedByLocation(List<int> location, string duration, string chargeBoxId)
        {
            List<MilesAddedByLocationResponse>? finalon = null;
            MilesAddedByLocationChartResponse obj = new MilesAddedByLocationChartResponse();
            DispenserByLocationIdResponse dispenserByLocationIdResponse = new DispenserByLocationIdResponse();
            try
            {
                if (string.IsNullOrEmpty(duration) || duration.ToLower() == "string")
                    duration = "1";
                
                LevelIIntervalDuration Miobj = await _locationRepository.GetAllLevelIIntervalDuration(duration);
                duration = Miobj?.duration ?? "1";
                TimeSpan interval = Miobj?.interval ?? TimeSpan.Zero;
                string laveltype = Miobj?.laveltype ?? string.Empty;

                List<long> locationList = await _locationRepository.GetAllLocationIdByObjectId();
                List<ChargingSessionByLocationBO> res = (from s in chargeBoxId != "" ? _dbContext.ChargingSessions.ToList().Where(o => chargeBoxId.Equals(o.DeviceId)) : _dbContext.ChargingSessions.ToList()
                                                         where s.StartTime >= DateTime.Now.AddDays(-Convert.ToInt32(duration)) && s.StartTime <= DateTime.Now
                                                         join charger in _dbContext.Charger on s.ChargerId equals charger.Id
                                                         join locations in location.Count > 0 ? _dbContext.Locations.Where(x => location.Contains((int)(x.Id)) && locationList.Contains(x.Id)) : _dbContext.Locations.Where(x => locationList.Contains(x.Id)) on charger.LocationId equals locations.Id
                                                         select new ChargingSessionByLocationBO
                                                         {
                                                             Id = s.Id,
                                                             ChargerId = s.ChargerId,
                                                             StartMeterValue = s.StartMeterValue,
                                                             StartSoc = s.StartSoc,
                                                             StartTime = s.StartTime,
                                                             EndMeterValue = s.EndMeterValue,
                                                             EndSoc = s.EndSoc,
                                                             EndTime = s.EndTime,
                                                             LocationId = charger.LocationId,
                                                             LocationName = locations.LocationName,
                                                             LocationStatusName = "",
                                                             LocationStatusId = 0,
                                                             ChargeBoxId = charger.ChargeBoxId,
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
                                                             SerialNumber = "",
                                                         }).ToList();

                finalon = null;
                if (res.Count <= 0)
                {
                    finalon = getstatus(duration);
                }
                else
                {
                    finalon = res
                .GroupBy(x => new { x.times })
                .Select(y => new MilesAddedByLocationResponse()
                {
                    svalue = y.Max(f => f.svalue),
                    Times = y.Key.times.Length >= 2 ? y.Key.times : "0" + y.Key.times,
                    RangeAdded = Math.Round((Convert.ToDouble((y.Sum(t => t.EndMeterValue)) - (Convert.ToDouble(y.Sum(t => t.StartMeterValue)) <= 0 ? 0 : Convert.ToDouble(y.Sum(t => t.StartMeterValue)))) / (100 * Convert.ToDouble(fuleeffersiancy)))/1000, 2)
                }
                ).OrderBy(t => t.svalue).ToList();
                }
                if (finalon.Count > 0)
                    obj.StatusMessage = "Record Found";
                else
                    obj.StatusMessage = "Record not Found";
                obj.StatusCode = 200;
                obj.data = finalon;
            }
            catch (Exception ex)
            {
                Log.Information("error occurred :" + ex.Message);
                obj.StatusMessage = "Failed!";
                obj.StatusCode = 404;
                obj.data = null;
            }
            return obj;
        }
        public List<MilesAddedByLocationResponse> getstatus(string duration)
        {
            var chargingSessionByLocationBOs = new List<MilesAddedByLocationResponse>();
            string laveltype = "time";
            TimeSpan interval = new TimeSpan(4, 0, 0);
            var now = DateTime.UtcNow;

            if (duration == "1")
            {
                interval = new TimeSpan(4, 0, 0);
                chargingSessionByLocationBOs.Add(new MilesAddedByLocationResponse()
                {
                    Times = "04",
                    svalue = "04",
                    RangeAdded = 0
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
                    chargingSessionByLocationBOs.Add(new MilesAddedByLocationResponse()
                    {
                        Times = date.ToString("dddd"),
                        RangeAdded = 0,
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
                    chargingSessionByLocationBOs.Add(new MilesAddedByLocationResponse()
                    {
                        Times = date.ToString("dd-MM-yyyy"),
                        RangeAdded = 0,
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
                    chargingSessionByLocationBOs.Add(new MilesAddedByLocationResponse()
                    {
                        Times = date.ToString("MMMM"),
                        RangeAdded = 0,
                        svalue = aligned.ToString("MM")
                    });
                }
            }
            return chargingSessionByLocationBOs;
        }
    }
}
