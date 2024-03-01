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
        TokenBase _tokenBase;
        public UpcomingSessionByLocationIDRepository(Infrastructure.DBContext.dbContext dbContext, TokenBase token) : base(dbContext,token)
        {
            _tokenBase = token;
        }


        async Task<UpcomingSessionBOForChartResponse> IUpcomingSessionByLocationIDRepository.GetUpcomingSessionByLocationID(List<int> location, string opratorid)
        {
            UpcomingSessionBOForChartResponse obj = new UpcomingSessionBOForChartResponse();
            DispenserByLocationIdResponse dispenserByLocationIdResponse = new DispenserByLocationIdResponse();
            try
            {
                

               List<UpcomingSessionsResponse> res = (from s in _dbContext.ChargerStatuses.ToList() where  s.ReservationExpiryDate is not null
                                                     join charger in _dbContext.Charger on s.ChargerId equals charger.Id
                                                     join locations in location.Count > 0 ? _dbContext.Locations.Where(x => location.Contains((int)x.Id)) : _dbContext.Locations on charger.LocationId equals locations.Id
                                                     join userMap in _dbContext.OperatorUserMapper.Where(x => x.UserId == (_dbContext.Users.Where(z => z.ObjectId.Equals(_tokenBase.getObjectId())).FirstOrDefault().Id))
                                                     on locations.Id equals userMap.LocationId

                                                     select new UpcomingSessionChartBO
                                               { 
                                                   value= locations.LocationName,
           
                                               }).ToList<UpcomingSessionChartBO>().GroupBy(x => new { x.value })
                .Select(y => new UpcomingSessionsResponse()
                {
                    value = y.Max(f => f.value),
                    Counts = y.Count()
                }
                ).OrderBy(t => t.value).ToList<UpcomingSessionsResponse>();


                if (res.Count <= 0)
                {
                    res = getstatus();
                    obj.StatusMessage = "Record not Found";
                    //obj.StatusMessage = "Record Found";

                }
                else
                { obj.StatusMessage = "Record Found";
                    //obj.StatusMessage = "Record not Found";
                }
                    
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
        public List<UpcomingSessionsResponse> getstatus()
        {
            List<UpcomingSessionsResponse> chargingSessionByLocationBOs = new List<UpcomingSessionsResponse>();


            chargingSessionByLocationBOs.Add(new UpcomingSessionsResponse() { value = "", Counts = 0 });
            //chargingSessionByLocationBOs.Add(new UpcomingSessionsResponse() { value = "", Counts = 0 });
            //chargingSessionByLocationBOs.Add(new UpcomingSessionsResponse() { value = "", Counts = 0 });
            //chargingSessionByLocationBOs.Add(new UpcomingSessionsResponse() { value = "", Counts = 0 });
            return chargingSessionByLocationBOs;
        }
           
           

        
    }
}
