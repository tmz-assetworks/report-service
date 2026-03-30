using ReportService.Core.Entities.Charger;
using ReportService.Core.Repositories;
using ReportService.Core.Repository.Base;
using ReportService.Core.Response;
using ReportService.Helper;
using ReportService.Infrastructure.Helper;
using ReportService.Infrastructure.Repositories.Repository;
using Serilog;

namespace ReportService.Infrastructure.Repositories
{
    public class ChargingSessionRepository : OcppRepository<ChargerSessionByLocationResponse>, IChargerSessionRepository
    {
        private readonly ILocationRepository _locationRepository;
        private const string StatusCharging = "Charging";
        private const string StatusCompleted = "Completed";
        private const string StatusInterrupted = "Interrupted";
        public ChargingSessionRepository(Infrastructure.DBContext.dbContext dbContext, ILocationRepository locationRepository, TokenBase token) : base(dbContext, token)
        {
            _locationRepository = locationRepository;
        }
        async Task<ChargingSessionByLocationForChartResponse> IChargerSessionRepository.GetChargerSession(List<int> locations, string duration, string ChargeBoxId)
        {
            ChargingSessionByLocationForChartResponse obj = new ChargingSessionByLocationForChartResponse();

            DispenserByLocationIdResponse dispenserByLocationIdResponse = new DispenserByLocationIdResponse();
            try
            {
                if (string.IsNullOrEmpty(duration) || duration.ToLower() == "string")
                    duration = "1";
                LevelIIntervalDuration Cslobj = await _locationRepository.GetAllLevelIIntervalDuration(duration);
                duration = Cslobj?.duration ?? "1";
                TimeSpan interval = Cslobj?.interval ?? TimeSpan.Zero;
                string laveltype = Cslobj?.laveltype ?? string.Empty;
                List<long> locationList = await _locationRepository.GetAllLocationIdByObjectId();
                List<ChargingSessionByLocationBO> res = (from s in ChargeBoxId != "" ? _dbContext.ChargingSessions.ToList().Where(o => ChargeBoxId.Equals(o.DeviceId) && o.DeviceId != null) : _dbContext.ChargingSessions.ToList()
                                                         where s.StartTime >= DateTime.Now.AddDays(-Convert.ToInt32(duration)) && s.StartTime <= DateTime.Now
                                                         join charger in _dbContext.Charger on s.ChargerId equals charger.Id
                                                         join location in locations.Count > 0 ? _dbContext.Locations.Where(x => locations.Contains((int)(x.Id)) && locationList.Contains(x.Id)) : _dbContext.Locations.Where(x => locationList.Contains(x.Id)) on charger.LocationId equals location.Id
                                                         select new ChargingSessionByLocationBO
                                                         {
                                                             Id = s.Id,
                                                             ChargerId = s.ChargerId,
                                                             ChargingCost = s.ChargingCost,
                                                             ChargingStatus = s.ChargingStatus,
                                                             ConnectorId = s.ConnectorId,
                                                             DeviceId = s.DeviceId,
                                                             ReasonForStop = s.ReasonForStop,
                                                             StartMeterValue = s.StartMeterValue,
                                                             StartSoc = s.StartSoc,
                                                             StartTime = s.StartTime,
                                                             EndMeterValue = s.EndMeterValue,
                                                             EndSoc = s.EndSoc,
                                                             EndTime = s.EndTime,
                                                             CreatedAt = s.CreatedAt,
                                                             ModifiedAt = s.ModifiedAt,
                                                             LocationId = charger.LocationId,
                                                             LocationName = location.LocationName,
                                                             ContactPersonName = location.ContactPersonName,
                                                             AddressLine1 = "",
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

                List<ChargingSessionByLocationChartBO>? finalon = null;
                if (!string.IsNullOrEmpty(ChargeBoxId))
                {
                    if (res != null)
                    {
                        res = res.Where(f => f.ChargeBoxId == ChargeBoxId).ToList();
                    }
                }
                if (res.Count <= 0)
                {
                    finalon = getstatus(duration);
                }
                else
                {
                    finalon = res
                   .GroupBy(x => new { x.times, x.ChargingStatus })
                   .Select(y => new ChargingSessionByLocationChartBO()
                   {
                       ChargingStatus = y.Key.ChargingStatus,
                       svalue = y.Max(f => f.svalue),
                       times = y.Key.times.Length >= 2 ? y.Key.times : "0" + y.Key.times,
                       Counts = y.ToList().Count,
                       Color = Extensions.GetColorCodesByChargingSession(y.Key.ChargingStatus)
                   }).OrderBy(t => Convert.ToInt32(t.svalue)).ThenBy(t => t.ChargingStatus).ToList();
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
                Log.Error(ex, "Error occurred while processing request");
                obj.StatusMessage = "Operation failed!";
                obj.StatusCode = 404;
                obj.data = null;
            }
            return obj;
        }
        public List<ChargingSessionByLocationChartBO> getstatus(string duration)
        {
            var chargingSessionByLocationBOs = new List<ChargingSessionByLocationChartBO>();
            string laveltype = "time";
            TimeSpan interval = new TimeSpan(4, 0, 0);
            var now = DateTime.UtcNow; 
            if (duration == "1")
            {
                interval = new TimeSpan(4, 0, 0);
                string[] times = { "04", "08", "12", "16" };
                string[] statuses = { StatusCharging, StatusCompleted, StatusInterrupted, StatusCompleted };

                for (int i = 0; i < times.Length; i++)
                {
                    chargingSessionByLocationBOs.Add(new ChargingSessionByLocationChartBO()
                    {
                        times = times[i],
                        ChargingStatus = statuses[i],
                        Color = Extensions.GetColorCodesByChargingSession(statuses[i]),
                        svalue = times[i]
                    });
                }
            }
            else if (duration == "6")
            {
                interval = new TimeSpan(24, 0, 0);
                laveltype = "day";
                string[] statuses = { StatusCharging, StatusCompleted, StatusInterrupted, StatusCompleted };

                for (int i = 1; i <= 4; i++)
                {
                    var date = now.AddDays(-i);

                    var aligned = new DateTime((date.Ticks / interval.Ticks) * interval.Ticks, DateTimeKind.Utc);
                    chargingSessionByLocationBOs.Add(new ChargingSessionByLocationChartBO()
                    {
                        times = date.ToString("dddd"),
                        ChargingStatus = statuses[i - 1],
                        Color = Extensions.GetColorCodesByChargingSession(statuses[i - 1]),
                        svalue = aligned.ToString("MMdd")
                    });
                }
            }
            else if (duration == "28")
            {
                interval = new TimeSpan(24 * 7, 0, 0);
                laveltype = "date";

                int[] days = { 6, 12, 18, 24 };
                string[] statuses = { StatusCharging, StatusCompleted, StatusInterrupted, StatusCompleted };

                for (int i = 0; i < days.Length; i++)
                {
                    var date = now.AddDays(-days[i]);
                    var aligned = new DateTime( (date.Ticks / interval.Ticks) * interval.Ticks, DateTimeKind.Utc);
                    chargingSessionByLocationBOs.Add(new ChargingSessionByLocationChartBO()
                    {
                        times = date.ToString("dd-MM-yyyy"),
                        ChargingStatus = statuses[i],
                        Color = Extensions.GetColorCodesByChargingSession(statuses[i]),
                        svalue = aligned.ToString("MMdd")
                    });
                }
            }
            else if (duration == "90")
            {
                interval = new TimeSpan(24, 0, 0);
                laveltype = "month";
                string[] statuses = { StatusCharging, StatusCompleted, StatusInterrupted, StatusCompleted };

                for (int i = 1; i <= 4; i++)
                {
                    var date = now.AddMonths(-i);
                    var aligned = new DateTime( (date.Ticks / interval.Ticks) * interval.Ticks, DateTimeKind.Utc);

                    chargingSessionByLocationBOs.Add(new ChargingSessionByLocationChartBO()
                    {
                        times = date.ToString("MMMM"),
                        ChargingStatus = statuses[i - 1],
                        Color = Extensions.GetColorCodesByChargingSession(statuses[i - 1]),
                        svalue = aligned.ToString("MM")
                    });
                }
            }

            return chargingSessionByLocationBOs;
        }

    }
}