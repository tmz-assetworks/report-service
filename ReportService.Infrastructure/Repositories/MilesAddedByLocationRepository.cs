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
        private IConfiguration Configuration;
        private readonly string  fuleeffersiancy="";
        public MilesAddedByLocationRepository(IConfiguration iConfig, Infrastructure.DBContext.dbContext dbContext,TokenBase token) : base(dbContext,token)
        {
            Configuration = iConfig;
            fuleeffersiancy = this.Configuration.GetSection("Variable")["fuleeffersiancy"];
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
                string callingMethoddispenser = APIConstant.GetDispenserByLocations;
                string dd = JsonConvert.SerializeObject(new LocationOpratorRequest()
                {
                    OperatorId = "",
                    LocationIds = location
                });
                StringContent httpContent = new StringContent(dd, Encoding.UTF8, "application/json");

                HttpResponseMessage responsedispenser = await Helpers.Helper.GetCallAssetWithBodyAuthAPIAsync(callingMethoddispenser, httpContent,_token.acces_token);

                var DispenserByLocation = await responsedispenser.Content.ReadAsStringAsync();

                dispenserByLocationIdResponse = JsonConvert.DeserializeObject<DispenserByLocationIdResponse>(DispenserByLocation);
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
                List<ChargingSessionByLocationBO> res = (from s in _dbContext.ChargingSessions.ToList()
                                                         where s.StartTime >= DateTime.Now.AddDays(-Convert.ToInt32(duration)) && s.StartTime <= DateTime.Now
                                                         join c in dispenserByLocationIdResponse.data.ToList<DispenserByLocation>()
                                                         on s.ChargerId equals c.DispenserId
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

                                                             LocationId = c.LocationId,
                                                             LocationName = c.LocationName,
                                                             LocationStatusName = c.LocationStatusName,
                                                             LocationStatusId = c.LocationStatusId,
                                                             ChargeBoxId = c.ChargeBoxId,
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

                                                             SerialNumber = c.SerialNumber,
                                                         }).ToList<ChargingSessionByLocationBO>();

                
                finalon = null;
                if (!string.IsNullOrEmpty(chargeBoxId))
                {
                    if (res != null)
                    {
                        res = res.Where(f => f.ChargeBoxId == chargeBoxId).ToList();
                    }
                }
                finalon = res
                .GroupBy(x => new { x.times })
                .Select(y => new MilesAddedByLocationResponse()
                {
                    // Times = y.Key.times.Length == 2 ? y.Key.times : "0" + y.Key.times,
                    svalue = y.Max(f => f.svalue),
                    Times = y.Key.times.Length >= 2 ? y.Key.times : "0" + y.Key.times,
                    RangeAdded = Math.Round((Convert.ToDouble(y.Sum(t => t.EndMeterValue)) - (Convert.ToDouble(y.Sum(t => t.StartMeterValue)) <= 0 ? 0 : Convert.ToDouble(y.Sum(t => t.StartMeterValue)))) / (100 * Convert.ToDouble(fuleeffersiancy)), 2)

                }
                ).OrderBy(t => t.svalue).ToList<MilesAddedByLocationResponse>();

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
    }
}
