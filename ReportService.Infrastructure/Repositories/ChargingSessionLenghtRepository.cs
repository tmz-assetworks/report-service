using ReportService.Core.Entities.Charger;
using ReportService.Core.Repository.Base;
using ReportService.Core.Response;
using ReportService.Infrastructure.Repositories.Repository;
using Serilog;

namespace ReportService.Infrastructure.Repositories
{
    public class ChargingSessionLenghtRepository : OcppRepository<ChargerSessionByLocationResponse>, IChargerSessionLenghtRepository
    {
        private readonly ILocationRepository _locationRepository;
        public ChargingSessionLenghtRepository(Infrastructure.DBContext.dbContext dbContext, ILocationRepository locationRepository, Helper.TokenBase token) : base(dbContext, token)
        {
            _locationRepository = locationRepository;
        }
        async Task<ChargingSessionLenghtByLocationForChartResponse> IChargerSessionLenghtRepository.GetChargerSessionLenght(List<int> locations, string duration, string ChargeBoxId)
        {
            ChargingSessionLenghtByLocationForChartResponse obj = new ChargingSessionLenghtByLocationForChartResponse();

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
                List<ChargingSessionByLocationBO> res = (from s in _dbContext.ChargingSessions.ToList()
                                                         where s.StartTime >= DateTime.Now.AddDays(-Convert.ToInt32(duration)) && s.StartTime <= DateTime.Now
                                                         join charger in _dbContext.Charger on s.ChargerId equals charger.Id
                                                         join location in locations.Count > 0 ? _dbContext.Locations.Where(x => locations.Contains((int)(x.Id)) && locationList.Contains(x.Id)) : _dbContext.Locations.Where(x => locationList.Contains(x.Id)) on charger.LocationId equals location.Id
                                                         select new ChargingSessionByLocationBO
                                                         {
                                                             Id = s.Id,
                                                             SessionLenght = (s.EndMeterValue - (s.StartMeterValue <= 0 ? 0 : s.StartMeterValue)),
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
                                                             SessionLenghtInMinutes = (s.EndTime.HasValue && s.StartTime.HasValue) ? (s.EndTime.Value - s.StartTime.Value).TotalMinutes : 0
                                                         }).ToList();

                List<ChargingSessionLenghtByLocationChartBO>? finalon = null;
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
                    .GroupBy(x => new { x.times })
                    .Select(y => new ChargingSessionLenghtByLocationChartBO()
                    {
                        svalue = y.Max(f => f.svalue),
                        times = y.Key.times?.Length >= 2 ? y.Key.times : "0" + y.Key.times,
                        SessionLenght = Convert.ToInt32(y.Sum(t => t.SessionLenght) / 1000),
                        SessionLenghtInMinutes = Convert.ToInt32(y.Sum(t => t.SessionLenghtInMinutes ?? 0)),

                    }
                    ).Where(e => e.SessionLenght > 0).OrderBy(t => Convert.ToInt32(t.svalue)).ToList();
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
                Log.Fatal(ex, "Host terminated unexpected !");
                obj.StatusMessage = "Operation failed!";
                obj.StatusCode = 404;
                obj.data = null;
            }
            return obj;
        }

        public List<ChargingSessionLenghtByLocationChartBO> getstatus(string duration)
        {
            var chargingSessionByLocationBOs = new List<ChargingSessionLenghtByLocationChartBO>();
            string laveltype = "time";
            TimeSpan interval = new TimeSpan(4, 0, 0);
            var now = DateTime.UtcNow;
            if (duration == "1")
            {
                interval = new TimeSpan(4, 0, 0);
                chargingSessionByLocationBOs.Add(new ChargingSessionLenghtByLocationChartBO()
                {
                    times = "04",
                    SessionLenght = 0,
                    SessionLenghtInMinutes = 0,
                    svalue = "04"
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
                    chargingSessionByLocationBOs.Add(new ChargingSessionLenghtByLocationChartBO()
                    {
                        times = date.ToString("dddd"),
                        SessionLenght = 0,
                        SessionLenghtInMinutes = 0,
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
                    chargingSessionByLocationBOs.Add(new ChargingSessionLenghtByLocationChartBO()
                    {
                        times = date.ToString("dd-MM-yyyy"),
                        SessionLenght = 0,
                        SessionLenghtInMinutes = 0,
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
                    chargingSessionByLocationBOs.Add(new ChargingSessionLenghtByLocationChartBO()
                    {
                        times = date.ToString("MMMM"),
                        SessionLenght = 0,
                        SessionLenghtInMinutes = 0,
                        svalue = aligned.ToString("MM")
                    });
                }
            }
            return chargingSessionByLocationBOs;
        }
    }
}