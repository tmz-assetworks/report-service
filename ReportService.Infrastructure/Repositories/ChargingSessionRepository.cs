using Newtonsoft.Json;
using ReportService.Core.Repositories;
using ReportService.Core.Entities.Charger;
using ReportService.Core.Response;
using ReportService.Helper;
using ReportService.Infrastructure.Repositories.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ReportService.Infrastructure.Helper;
using ReportService.Core.Repository.Base;

namespace ReportService.Infrastructure.Repositories
{
    public class ChargingSessionRepository : OcppRepository<ChargerSessionByLocationResponse>, IChargerSessionRepository
    {
        TokenBase _tokenBase;
        private readonly ILocationRepository _locationRepository;
        public ChargingSessionRepository(Infrastructure.DBContext.dbContext dbContext, ILocationRepository locationRepository, TokenBase token) : base(dbContext, token)
        {
            _locationRepository = locationRepository;
            _tokenBase = token;
        }
        async Task<ChargingSessionByLocationForChartResponse> IChargerSessionRepository.GetChargerSession(List<int> locations, string duration, string ChargeBoxId)
        {
            ChargingSessionByLocationForChartResponse obj = new ChargingSessionByLocationForChartResponse();

            DispenserByLocationIdResponse dispenserByLocationIdResponse = new DispenserByLocationIdResponse();
            try
            {
                if (string.IsNullOrEmpty(duration) || duration.ToLower() == "string")
                    duration = "1";


                string laveltype = "time";
                TimeSpan interval = new TimeSpan(4, 0, 0);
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
                                                             // times = (s.StartTime.HasValue == true ? s.StartTime.ToString() : "").Split(" ")[1].Split(":")[0].ToString(),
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
                                                         }).ToList<ChargingSessionByLocationBO>();

                List<ChargingSessionByLocationChartBO> finalon = null;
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
                    }
                    ).OrderBy(t => (t.svalue, t.ChargingStatus)).ToList<ChargingSessionByLocationChartBO>();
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
        public List<ChargingSessionByLocationChartBO> getstatus(string duration)
        {
            List<ChargingSessionByLocationChartBO> chargingSessionByLocationBOs = new List<ChargingSessionByLocationChartBO>();
        
            string laveltype = "time";
            TimeSpan interval = new TimeSpan(4, 0, 0);
            if (duration == "1")
            {
                duration = "1";
                interval = new TimeSpan(4, 0, 0);
                chargingSessionByLocationBOs.Add(new ChargingSessionByLocationChartBO() { times = "04", ChargingStatus = "Charging", Color = Extensions.GetColorCodesByChargingSession("Charging"), svalue = "04" });
                chargingSessionByLocationBOs.Add(new ChargingSessionByLocationChartBO() { times = "08", ChargingStatus = "Completed", Color = Extensions.GetColorCodesByChargingSession("Completed"), svalue = "08" });
                chargingSessionByLocationBOs.Add(new ChargingSessionByLocationChartBO() { times = "12", ChargingStatus = "Interrupted", Color = Extensions.GetColorCodesByChargingSession("Interrupted"), svalue = "12" });
                chargingSessionByLocationBOs.Add(new ChargingSessionByLocationChartBO() { times = "16", ChargingStatus = "Completed", Color = Extensions.GetColorCodesByChargingSession("Completed"), svalue = "16" });

            }
            if (duration == "6")
            {
                duration = "6";
                interval = new TimeSpan(24, 0, 0);
                laveltype = "day";

                chargingSessionByLocationBOs.Add(new ChargingSessionByLocationChartBO() { times = DateTime.Now.AddDays(-1).ToString("dddd"), ChargingStatus = "Charging", Color = Extensions.GetColorCodesByChargingSession("Charging"), svalue = (new DateTime((DateTime.Now.AddDays(-1).Ticks / interval.Ticks) * interval.Ticks)).ToString("MMdd") });
                chargingSessionByLocationBOs.Add(new ChargingSessionByLocationChartBO() { times = DateTime.Now.AddDays(-2).ToString("dddd"), ChargingStatus = "Completed", Color = Extensions.GetColorCodesByChargingSession("Completed"), svalue = (new DateTime((DateTime.Now.AddDays(-2).Ticks / interval.Ticks) * interval.Ticks)).ToString("MMdd") });
                chargingSessionByLocationBOs.Add(new ChargingSessionByLocationChartBO() { times = DateTime.Now.AddDays(-3).ToString("dddd"), ChargingStatus = "Interrupted", Color = Extensions.GetColorCodesByChargingSession("Interrupted"), svalue = (new DateTime((DateTime.Now.AddDays(-3).Ticks / interval.Ticks) * interval.Ticks)).ToString("MMdd") });
                chargingSessionByLocationBOs.Add(new ChargingSessionByLocationChartBO() { times = DateTime.Now.AddDays(-4).ToString("dddd"), ChargingStatus = "Completed", Color = Extensions.GetColorCodesByChargingSession("Completed"), svalue = (new DateTime((DateTime.Now.AddDays(-4).Ticks / interval.Ticks) * interval.Ticks)).ToString("MMdd") });

            }
            else
            if (duration == "28")
            {
               
                interval = new TimeSpan(24 * 7, 0, 0);
                laveltype = "date";

                chargingSessionByLocationBOs.Add(new ChargingSessionByLocationChartBO() { times = DateTime.Now.AddDays(-6).ToString("dd-MM-yyyy"), ChargingStatus = "Charging", Color = Extensions.GetColorCodesByChargingSession("Charging"), svalue = (new DateTime((DateTime.Now.AddDays(-6).Ticks / interval.Ticks) * interval.Ticks)).ToString("MMdd") });
                chargingSessionByLocationBOs.Add(new ChargingSessionByLocationChartBO() { times = DateTime.Now.AddDays(-12).ToString("dd-MM-yyyy"), ChargingStatus = "Completed", Color = Extensions.GetColorCodesByChargingSession("Completed"), svalue = (new DateTime((DateTime.Now.AddDays(-12).Ticks / interval.Ticks) * interval.Ticks)).ToString("MMdd") });
                chargingSessionByLocationBOs.Add(new ChargingSessionByLocationChartBO() { times = DateTime.Now.AddDays(-18).ToString("dd-MM-yyyy"), ChargingStatus = "Interrupted", Color = Extensions.GetColorCodesByChargingSession("Interrupted"), svalue = (new DateTime((DateTime.Now.AddDays(-18).Ticks / interval.Ticks) * interval.Ticks)).ToString("MMdd") });
                chargingSessionByLocationBOs.Add(new ChargingSessionByLocationChartBO() { times = DateTime.Now.AddDays(-24).ToString("dd-MM-yyyy"), ChargingStatus = "Completed", Color = Extensions.GetColorCodesByChargingSession("Completed"), svalue = (new DateTime((DateTime.Now.AddDays(-24).Ticks / interval.Ticks) * interval.Ticks)).ToString("MMdd") });
            }
            else
            if (duration == "90")
            {
                interval = new TimeSpan(24, 0, 0);
                laveltype = "month";
                chargingSessionByLocationBOs.Add(new ChargingSessionByLocationChartBO() { times = DateTime.Now.AddMonths(-1).ToString("MMMM"), ChargingStatus = "Charging", Color = Extensions.GetColorCodesByChargingSession("Charging"), svalue = (new DateTime((DateTime.Now.AddMonths(-1).Ticks / interval.Ticks) * interval.Ticks)).ToString("MM") });
                chargingSessionByLocationBOs.Add(new ChargingSessionByLocationChartBO() { times = DateTime.Now.AddMonths(-2).ToString("MMMM"), ChargingStatus = "Completed", Color = Extensions.GetColorCodesByChargingSession("Completed"), svalue = (new DateTime((DateTime.Now.AddMonths(-2).Ticks / interval.Ticks) * interval.Ticks)).ToString("MM") });
                chargingSessionByLocationBOs.Add(new ChargingSessionByLocationChartBO() { times = DateTime.Now.AddMonths(-3).ToString("MMMM"), ChargingStatus = "Interrupted", Color = Extensions.GetColorCodesByChargingSession("Interrupted"), svalue = (new DateTime((DateTime.Now.AddMonths(-3).Ticks / interval.Ticks) * interval.Ticks)).ToString("MM") });
                chargingSessionByLocationBOs.Add(new ChargingSessionByLocationChartBO() { times = DateTime.Now.AddMonths(-4).ToString("MMMM"), ChargingStatus = "Completed", Color = Extensions.GetColorCodesByChargingSession("Completed"), svalue = (new DateTime((DateTime.Now.AddMonths(-4).Ticks / interval.Ticks) * interval.Ticks)).ToString("MM") });


            }
            return chargingSessionByLocationBOs;
                                     
        }

    }
}
