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

namespace ReportService.Infrastructure.Repositories
{
    public class ChargingSessionLenghtRepository : OcppRepository<ChargerSessionByLocationResponse>, IChargerSessionLenghtRepository
    {
        public ChargingSessionLenghtRepository(Infrastructure.DBContext.dbContext dbContext, Helper.TokenBase token) : base(dbContext,token)
        {

        }
        async Task<ChargingSessionLenghtByLocationForChartResponse> IChargerSessionLenghtRepository.GetChargerSessionLenght(List<int> location, string duration, string ChargeBoxId)
        {
            ChargingSessionLenghtByLocationForChartResponse obj = new ChargingSessionLenghtByLocationForChartResponse();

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

                                                             SerialNumber = c.SerialNumber,
                                                         }).ToList<ChargingSessionByLocationBO>();

                List<ChargingSessionLenghtByLocationChartBO> finalon = null;
                if (!string.IsNullOrEmpty(ChargeBoxId))
                {
                    if (res != null)
                    {
                        res = res.Where(f => f.ChargeBoxId == ChargeBoxId).ToList();
                    }
                }
                finalon = res
                .GroupBy(x => new { x.times })
                .Select(y => new ChargingSessionLenghtByLocationChartBO()
                {
                    svalue = y.Max(f => f.svalue),
                    times = y.Key.times.Length >= 2 ? y.Key.times : "0" + y.Key.times,
                    SessionLenght = y.Sum(t => t.SessionLenght),

                }
                ).OrderBy(t => (t.svalue)).Where(e=>e.SessionLenght>0).ToList<ChargingSessionLenghtByLocationChartBO>();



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
    }
}
