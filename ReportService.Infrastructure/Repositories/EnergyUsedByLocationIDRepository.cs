using Newtonsoft.Json;
using ReportService.Core.Repository.Base;
using ReportService.Core.Response;
//using ReportService.Core.Responses;
//using PortalRestService.Core.Responses;
using ReportService.Helper;
using ReportService.Infrastructure.Helper;
using ReportService.Infrastructure.Repositories.Repository;
using System.Text;

namespace ReportService.Infrastructure.Repositories
{
#pragma warning disable
    public class UpcomingSessionByLocationIDRepository : OcppRepository<UpcomingSessionBOForChartResponse>, IUpcomingSessionByLocationIDRepository
    {
        public UpcomingSessionByLocationIDRepository(Infrastructure.DBContext.dbContext dbContext, TokenBase token) : base(dbContext,token)
        {
        }


        async Task<UpcomingSessionBOForChartResponse> IUpcomingSessionByLocationIDRepository.GetUpcomingSessionByLocationID(List<int> location, string opratorid)
        {
            UpcomingSessionBOForChartResponse obj = new UpcomingSessionBOForChartResponse();
            DispenserByLocationIdResponse dispenserByLocationIdResponse = new DispenserByLocationIdResponse();
            try
            {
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



               List<UpcomingSessionsResponse> res = (from s in _dbContext.ChargerStatuses.ToList()
                                               where  s.ReservationExpiryDate is not null
                                               join c in dispenserByLocationIdResponse.data.ToList<DispenserByLocation>()
                                               on (long)s.ChargerId equals c.DispenserId
                                                      
                                                      select new UpcomingSessionChartBO
                                               { 
                                                   value=c.LocationName,
           
                                               }).ToList<UpcomingSessionChartBO>().GroupBy(x => new { x.value })
                .Select(y => new UpcomingSessionsResponse()
                {
                    value = y.Max(f => f.value),
                    Counts = y.Count()
                }
                ).OrderBy(t => t.value).ToList<UpcomingSessionsResponse>();


                if (res.Count > 0)
                    obj.StatusMessage = "Record Found";
                else
                    obj.StatusMessage = "Record not Found";
                obj.StatusCode = 200;
                obj.data = res;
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
