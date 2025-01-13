using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using ReportService.Core.Repository.Base;
using ReportService.Core.Response;
using ReportService.Helper;
using ReportService.Infrastructure.Helper;
using ReportService.Infrastructure.Repositories.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ReportService.Core.Response.MilesAddedByLocation;

namespace ReportService.Infrastructure.Repositories
{
    public class MilesAddedByLocationRepository : OcppRepository<MilesAddedByLocationChartResponse>, IMilesAddedByLocationQueryRepository
    {
        TokenBase _tokenBase;
        private IConfiguration Configuration;
        private readonly string  fuleeffersiancy="";
        private readonly ILocationRepository _locationRepository;
        public MilesAddedByLocationRepository(IConfiguration iConfig, Infrastructure.DBContext.dbContext dbContext, ILocationRepository locationRepository, TokenBase token) : base(dbContext,token)
        {
            Configuration = iConfig;
            fuleeffersiancy = this.Configuration.GetSection("Variable")["fuleeffersiancy"];
            _tokenBase = token;
            _locationRepository = locationRepository;
        }

        public Task<MilesAddedByLocationChartResponse> AddAsync(MilesAddedByLocationChartResponse entity)
        {
            throw new NotImplementedException();
        }

        public Task<MilesAddedByLocationChartResponse> DeleteActiveAsync(MilesAddedByLocationChartResponse entity, long id, string types)
        {
            throw new NotImplementedException();
        }

        public Task DeleteAsync(MilesAddedByLocationChartResponse entity)
        {
            throw new NotImplementedException();
        }

        public Task<MilesAddedByLocationChartResponse> DeleteDispenserAsync(MilesAddedByLocationChartResponse entity, long id, string types)
        {
            throw new NotImplementedException();
        }

        public Task<MilesAddedByLocationChartResponse> DeleteLocationAsync(MilesAddedByLocationChartResponse entity, long id, string types)
        {
            throw new NotImplementedException();
        }

        public Task<IReadOnlyList<MilesAddedByLocationChartResponse>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<MilesAddedByLocationChartResponse> GetByIdAsync(long id)
        {
            throw new NotImplementedException();
        }

        public Task<MilesAddedByLocationChartResponse> UpdateAsync(MilesAddedByLocationChartResponse entity, long id, string types)
        {
            throw new NotImplementedException();
        }

        public Task<MilesAddedByLocationChartResponse> UpdateAsync(MilesAddedByLocationChartResponse entity, long id)
        {
            throw new NotImplementedException();
        }

        async Task<MilesAddedByLocationChartResponse> IMilesAddedByLocationQueryRepository.GetMilesAddedByLocation(List<int> location, string duration, string chargeBoxId)
        {
            List<MilesAddedByLocationResponse> finalon = null;
            MilesAddedByLocationChartResponse obj = new MilesAddedByLocationChartResponse();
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
                                                             //times = (s.StartTime.HasValue == true ? s.StartTime.ToString() : "").Split(" ")[1].Split(":")[0].ToString(),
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
                    // Times = y.Key.times.Length == 2 ? y.Key.times : "0" + y.Key.times,
                    svalue = y.Max(f => f.svalue),
                    Times = y.Key.times.Length >= 2 ? y.Key.times : "0" + y.Key.times,
                    RangeAdded = Math.Round((Convert.ToDouble((y.Sum(t => t.EndMeterValue)) - (Convert.ToDouble(y.Sum(t => t.StartMeterValue)) <= 0 ? 0 : Convert.ToDouble(y.Sum(t => t.StartMeterValue)))) / (100 * Convert.ToDouble(fuleeffersiancy)))/1000, 2)

                }
                ).OrderBy(t => t.svalue).ToList<MilesAddedByLocationResponse>();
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
                obj.StatusMessage = "Failed!";
                obj.StatusCode = 404;
                obj.data = null;
            }
            return obj;
        }
        public List<MilesAddedByLocationResponse> getstatus(string duration)
        {
            List<MilesAddedByLocationResponse> chargingSessionByLocationBOs = new List<MilesAddedByLocationResponse>();

            string laveltype = "time";
            TimeSpan interval = new TimeSpan(4, 0, 0);
            if (duration == "1")
            {
                duration = "1";
                interval = new TimeSpan(4, 0, 0);
                chargingSessionByLocationBOs.Add(new MilesAddedByLocationResponse() { Times = "04", svalue = "04", RangeAdded=0 });


            }
            if (duration == "6")
            {
                duration = "6";
                interval = new TimeSpan(24, 0, 0);
                laveltype = "day";

                chargingSessionByLocationBOs.Add(new MilesAddedByLocationResponse() { Times = DateTime.Now.AddDays(-1).ToString("dddd"), RangeAdded = 0, svalue = (new DateTime((DateTime.Now.AddDays(-1).Ticks / interval.Ticks) * interval.Ticks)).ToString("MMdd") });
                chargingSessionByLocationBOs.Add(new MilesAddedByLocationResponse() { Times = DateTime.Now.AddDays(-2).ToString("dddd"), RangeAdded = 0, svalue = (new DateTime((DateTime.Now.AddDays(-2).Ticks / interval.Ticks) * interval.Ticks)).ToString("MMdd") });
                chargingSessionByLocationBOs.Add(new MilesAddedByLocationResponse() { Times = DateTime.Now.AddDays(-3).ToString("dddd"), RangeAdded = 0, svalue = (new DateTime((DateTime.Now.AddDays(-3).Ticks / interval.Ticks) * interval.Ticks)).ToString("MMdd") });
                chargingSessionByLocationBOs.Add(new MilesAddedByLocationResponse() { Times = DateTime.Now.AddDays(-4).ToString("dddd"), RangeAdded = 0, svalue = (new DateTime((DateTime.Now.AddDays(-4).Ticks / interval.Ticks) * interval.Ticks)).ToString("MMdd") });

            }
            else
            if (duration == "28")
            {

                interval = new TimeSpan(24 * 7, 0, 0);
                laveltype = "date";

                chargingSessionByLocationBOs.Add(new MilesAddedByLocationResponse() { Times = DateTime.Now.AddDays(-6).ToString("dd-MM-yyyy"), RangeAdded = 0, svalue = (new DateTime((DateTime.Now.AddDays(-6).Ticks / interval.Ticks) * interval.Ticks)).ToString("MMdd") });
                chargingSessionByLocationBOs.Add(new MilesAddedByLocationResponse() { Times = DateTime.Now.AddDays(-12).ToString("dd-MM-yyyy"), RangeAdded = 0, svalue = (new DateTime((DateTime.Now.AddDays(-12).Ticks / interval.Ticks) * interval.Ticks)).ToString("MMdd") });
                chargingSessionByLocationBOs.Add(new MilesAddedByLocationResponse() { Times = DateTime.Now.AddDays(-18).ToString("dd-MM-yyyy"), RangeAdded = 0, svalue = (new DateTime((DateTime.Now.AddDays(-18).Ticks / interval.Ticks) * interval.Ticks)).ToString("MMdd") });
                chargingSessionByLocationBOs.Add(new MilesAddedByLocationResponse() { Times = DateTime.Now.AddDays(-24).ToString("dd-MM-yyyy"), RangeAdded = 0, svalue = (new DateTime((DateTime.Now.AddDays(-24).Ticks / interval.Ticks) * interval.Ticks)).ToString("MMdd") });
            }
            else
            if (duration == "90")
            {
                interval = new TimeSpan(24, 0, 0);
                laveltype = "month";
                chargingSessionByLocationBOs.Add(new MilesAddedByLocationResponse() { Times = DateTime.Now.AddMonths(-1).ToString("MMMM"), RangeAdded = 0, svalue = (new DateTime((DateTime.Now.AddMonths(-1).Ticks / interval.Ticks) * interval.Ticks)).ToString("MM") });
                chargingSessionByLocationBOs.Add(new MilesAddedByLocationResponse() { Times = DateTime.Now.AddMonths(-2).ToString("MMMM"), RangeAdded = 0, svalue = (new DateTime((DateTime.Now.AddMonths(-2).Ticks / interval.Ticks) * interval.Ticks)).ToString("MM") });
                chargingSessionByLocationBOs.Add(new MilesAddedByLocationResponse() { Times = DateTime.Now.AddMonths(-3).ToString("MMMM"), RangeAdded = 0, svalue = (new DateTime((DateTime.Now.AddMonths(-3).Ticks / interval.Ticks) * interval.Ticks)).ToString("MM") });
                chargingSessionByLocationBOs.Add(new MilesAddedByLocationResponse() { Times = DateTime.Now.AddMonths(-4).ToString("MMMM"), RangeAdded = 0, svalue = (new DateTime((DateTime.Now.AddMonths(-4).Ticks / interval.Ticks) * interval.Ticks)).ToString("MM") });


            }
            return chargingSessionByLocationBOs;

        }
    }
}
