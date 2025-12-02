using Newtonsoft.Json;
using ReportService.Core.Repositories;
using ReportService.Core.Entities.Charger;
using ReportService.Core.Repository.Base;
using ReportService.Core.Response;
using ReportService.Helper;
using ReportService.Infrastructure.Repositories.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ReportService.Infrastructure.Helper;

namespace ReportService.Infrastructure.Repositories
{
    public class ChargingSessionLenghtRepository : OcppRepository<ChargerSessionByLocationResponse>, IChargerSessionLenghtRepository
    {
        private readonly ILocationRepository _locationRepository;
        public ChargingSessionLenghtRepository(Infrastructure.DBContext.dbContext dbContext, ILocationRepository locationRepository, Helper.TokenBase token) : base(dbContext,token)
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
                duration = Cslobj.duration;
                TimeSpan interval = Cslobj.interval;
                string laveltype = Cslobj.laveltype;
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
                                                             SessionLenghtInMinutes = s.EndTime.HasValue ? (s.EndTime.Value - s.StartTime.Value).TotalMinutes : 0
                                                         }).ToList<ChargingSessionByLocationBO>();

                List<ChargingSessionLenghtByLocationChartBO> finalon = null;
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
                        times = y.Key.times.Length >= 2 ? y.Key.times : "0" + y.Key.times,
                        SessionLenght = Convert.ToInt32(y.Sum(t => t.SessionLenght)/1000),
                        SessionLenghtInMinutes = Convert.ToInt32(y.Sum(t => t.SessionLenghtInMinutes ?? 0)),

                    }
                    ).OrderBy(t => (t.svalue)).Where(e => e.SessionLenght > 0).ToList<ChargingSessionLenghtByLocationChartBO>();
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
                obj.StatusMessage = "Operation failed!";
                obj.StatusCode = 404;
                obj.data = null;
            }
            return obj;
        }
        public List<ChargingSessionLenghtByLocationChartBO> getstatus(string duration)
        {
            List<ChargingSessionLenghtByLocationChartBO> chargingSessionByLocationBOs = new List<ChargingSessionLenghtByLocationChartBO>();

            string laveltype = "time";
            TimeSpan interval = new TimeSpan(4, 0, 0);
            if (duration == "1")
            {
                duration = "1";
                interval = new TimeSpan(4, 0, 0);
                chargingSessionByLocationBOs.Add(new ChargingSessionLenghtByLocationChartBO() { times = "04", SessionLenght = 0, SessionLenghtInMinutes = 0, svalue = "04" });
               

            }
            if (duration == "6")
            {
                duration = "6";
                interval = new TimeSpan(24, 0, 0);
                laveltype = "day";

                chargingSessionByLocationBOs.Add(new ChargingSessionLenghtByLocationChartBO() { times = DateTime.Now.AddDays(-1).ToString("dddd"), SessionLenght=0, SessionLenghtInMinutes = 0,  svalue = (new DateTime((DateTime.Now.AddDays(-1).Ticks / interval.Ticks) * interval.Ticks)).ToString("MMdd") });
                chargingSessionByLocationBOs.Add(new ChargingSessionLenghtByLocationChartBO() { times = DateTime.Now.AddDays(-2).ToString("dddd"), SessionLenght = 0, SessionLenghtInMinutes = 0, svalue = (new DateTime((DateTime.Now.AddDays(-2).Ticks / interval.Ticks) * interval.Ticks)).ToString("MMdd") });
                chargingSessionByLocationBOs.Add(new ChargingSessionLenghtByLocationChartBO() { times = DateTime.Now.AddDays(-3).ToString("dddd"), SessionLenght = 0, SessionLenghtInMinutes = 0, svalue = (new DateTime((DateTime.Now.AddDays(-3).Ticks / interval.Ticks) * interval.Ticks)).ToString("MMdd") });
                chargingSessionByLocationBOs.Add(new ChargingSessionLenghtByLocationChartBO() { times = DateTime.Now.AddDays(-4).ToString("dddd"), SessionLenght = 0, SessionLenghtInMinutes = 0, svalue = (new DateTime((DateTime.Now.AddDays(-4).Ticks / interval.Ticks) * interval.Ticks)).ToString("MMdd") });

            }
            else
            if (duration == "28")
            {

                interval = new TimeSpan(24 * 7, 0, 0);
                laveltype = "date";

                chargingSessionByLocationBOs.Add(new ChargingSessionLenghtByLocationChartBO() { times = DateTime.Now.AddDays(-6).ToString("dd-MM-yyyy"), SessionLenght = 0, SessionLenghtInMinutes = 0, svalue = (new DateTime((DateTime.Now.AddDays(-6).Ticks / interval.Ticks) * interval.Ticks)).ToString("MMdd") });
                chargingSessionByLocationBOs.Add(new ChargingSessionLenghtByLocationChartBO() { times = DateTime.Now.AddDays(-12).ToString("dd-MM-yyyy"), SessionLenght = 0, SessionLenghtInMinutes = 0, svalue = (new DateTime((DateTime.Now.AddDays(-12).Ticks / interval.Ticks) * interval.Ticks)).ToString("MMdd") });
                chargingSessionByLocationBOs.Add(new ChargingSessionLenghtByLocationChartBO() { times = DateTime.Now.AddDays(-18).ToString("dd-MM-yyyy"), SessionLenght = 0, SessionLenghtInMinutes = 0, svalue = (new DateTime((DateTime.Now.AddDays(-18).Ticks / interval.Ticks) * interval.Ticks)).ToString("MMdd") });
                chargingSessionByLocationBOs.Add(new ChargingSessionLenghtByLocationChartBO() { times = DateTime.Now.AddDays(-24).ToString("dd-MM-yyyy"), SessionLenght = 0, SessionLenghtInMinutes = 0, svalue = (new DateTime((DateTime.Now.AddDays(-24).Ticks / interval.Ticks) * interval.Ticks)).ToString("MMdd") });
            }
            else
            if (duration == "90")
            {
                interval = new TimeSpan(24, 0, 0);
                laveltype = "month";
                chargingSessionByLocationBOs.Add(new ChargingSessionLenghtByLocationChartBO() { times = DateTime.Now.AddMonths(-1).ToString("MMMM"), SessionLenght = 0, SessionLenghtInMinutes = 0, svalue = (new DateTime((DateTime.Now.AddMonths(-1).Ticks / interval.Ticks) * interval.Ticks)).ToString("MM") });
                chargingSessionByLocationBOs.Add(new ChargingSessionLenghtByLocationChartBO() { times = DateTime.Now.AddMonths(-2).ToString("MMMM"), SessionLenght = 0, SessionLenghtInMinutes = 0, svalue = (new DateTime((DateTime.Now.AddMonths(-2).Ticks / interval.Ticks) * interval.Ticks)).ToString("MM") });
                chargingSessionByLocationBOs.Add(new ChargingSessionLenghtByLocationChartBO() { times = DateTime.Now.AddMonths(-3).ToString("MMMM"), SessionLenght = 0, SessionLenghtInMinutes = 0, svalue = (new DateTime((DateTime.Now.AddMonths(-3).Ticks / interval.Ticks) * interval.Ticks)).ToString("MM") });
                chargingSessionByLocationBOs.Add(new ChargingSessionLenghtByLocationChartBO() { times = DateTime.Now.AddMonths(-4).ToString("MMMM"), SessionLenght = 0, SessionLenghtInMinutes = 0, svalue = (new DateTime((DateTime.Now.AddMonths(-4).Ticks / interval.Ticks) * interval.Ticks)).ToString("MM") });


            }
            return chargingSessionByLocationBOs;

        }
    }
}
