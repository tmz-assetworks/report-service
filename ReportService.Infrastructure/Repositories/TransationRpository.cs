using Nest;
using ReportService.Core.Entities;
using ReportService.Core.PagingHelper;
using ReportService.Core.Repository;
using ReportService.Core.Repository.Base;
using ReportService.Core.Response;
using ReportService.Infrastructure.DBContext;
using ReportService.Infrastructure.Helper;
using ReportService.Infrastructure.Repositories.Repository;
using System.Net;

namespace ReportService.Infrastructure.Repositories
{
    public class TransationRpository : OcppRepository<PaymentTransaction>, ITransationRepository
    {
        TokenBase _tokenBase;
        private readonly ILocationRepository _locationRepository;
        public TransationRpository(dbContext dbContext, ILocationRepository locationRepository, TokenBase token) : base(dbContext, token)
        {
            _tokenBase = token;
            _locationRepository = locationRepository;
        }

         Task<TransationResponse> ITransationRepository.GetTransation(TransationRequest transationRequest)
        {
            List<TransationReport> SubscriptionReport = new List<TransationReport>();
            TransationResponse transationReponse = new TransationResponse();
            try
            {
                if (!string.IsNullOrEmpty(transationRequest.OperatorId))
                {
                    List<YearlyTransation> Yearlyes = new List<YearlyTransation>();
                    List<MonthlyTransation> monthlies = new List<MonthlyTransation>();
                    if (_tokenBase.getRole().ToLower() == "admin")
                    {
                        monthlies = _dbContext.Locations.ToList().Join(_dbContext.PaymentTransaction, ayopp => ayopp.Id, aypy => aypy.LocationId, (ayopp, aypy) => new { ayopp, aypy }).GroupBy(y =>
                                               new
                                               {
                                                   y.aypy.CreatedOn.Month,
                                                   y.aypy.CreatedOn.Year
                                               }).Select(n => new MonthlyTransation()
                                               {
                                                   MontlyPrice = (float)n.Sum(x => x.aypy.TotalAmount),
                                                   MonthYear = n.Min(r => r.aypy.CreatedOn.ToString("MMM")) + ' ' + n.Key.Year.ToString(),
                                                   svalue = n.Min(r => r.aypy.CreatedOn.ToString("yyyyMM"))
                                               }).OrderBy(t => t.svalue).ToList();


                        Yearlyes = _dbContext.Locations.ToList().Join(_dbContext.PaymentTransaction, amopp => amopp.Id, ampy => ampy.LocationId, (amopp, ampy) => new { amopp, ampy }).GroupBy(y =>
                                                   new
                                                   {
                                                       y.ampy.CreatedOn.Year
                                                   }).Select(n => new YearlyTransation()
                                                   {
                                                       YearlyPrice = (float)n.Sum(x => x.ampy.TotalAmount),
                                                       Year = n.Key.Year.ToString()
                                                   }).OrderBy(t => t.Year).ToList();
                    }
                    else
                    {
                        monthlies = _dbContext.Users.ToList().Where(x => x.ObjectId == transationRequest.OperatorId).Join(_dbContext.OperatorUserMapper, u => u.Id, op => op.UserId, (u, op) => new { u, op }).Join(_dbContext.PaymentTransaction, opp => opp.op.LocationId, py => py.LocationId, (opp, py) => new { opp, py }).GroupBy(y =>
                                                   new
                                                   {
                                                       y.py.CreatedOn.Month,
                                                       y.py.CreatedOn.Year
                                                   }).Select(n => new MonthlyTransation()
                                                   {
                                                       MontlyPrice = (float)n.Sum(x => x.py.TotalAmount),
                                                       MonthYear = n.Min(r => r.py.CreatedOn.ToString("MMM")) + ' ' + n.Key.Year.ToString(),
                                                       svalue = n.Min(r => r.py.CreatedOn.ToString("yyyyMM"))
                                                   }).OrderBy(t => t.svalue).ToList();


                        Yearlyes = _dbContext.Users.ToList().Where(x => x.ObjectId == transationRequest.OperatorId).Join(_dbContext.OperatorUserMapper, u => u.Id, op => op.UserId, (u, op) => new { u, op }).Join(_dbContext.PaymentTransaction, opp => opp.op.LocationId, py => py.LocationId, (opp, py) => new { opp, py }).GroupBy(y =>
                                                   new
                                                   {
                                                       y.py.CreatedOn.Year
                                                   }).Select(n => new YearlyTransation()
                                                   {
                                                       YearlyPrice = (float)n.Sum(x => x.py.TotalAmount),
                                                       Year = n.Key.Year.ToString()
                                                   }).OrderBy(t => t.Year).ToList();
                    }

                    transationReponse.data =
                        new List<AllTransation>() {
                      new AllTransation(){
                      monthlydata = monthlies,
                      yearlydata = Yearlyes,
                       }
                       };
                    if (monthlies.Count > 0 || Yearlyes.Count > 0)
                    {
                        transationReponse.StatusMessage = "record  found";
                        transationReponse.StatusCode = (int)HttpStatusCode.OK;
                    }
                    else
                    {
                        transationReponse.StatusMessage = "record not found";
                        transationReponse.StatusCode = (int)HttpStatusCode.OK;
                        transationReponse.data = null;
                    }
                }
                else
                {
                    transationReponse.StatusMessage = "record not found";
                    transationReponse.StatusCode = (int)HttpStatusCode.OK;
                    transationReponse.data = null;
                }
            }
            catch (Exception ex)
            {
                transationReponse.StatusMessage = "Please check request";
                transationReponse.StatusCode = (int)HttpStatusCode.BadRequest;
                transationReponse.data = null;

            }
             return Task.FromResult(transationReponse);
        }

        async Task<List<GetTransaction>> GetAllTransactionOld(AllTransactionRequest transactionRequest)
        {
            List<GetTransaction> result= new List<GetTransaction>();
            AllTransactionResponse transactionrepo = new AllTransactionResponse();
            try
            {
                if (!string.IsNullOrEmpty(transactionRequest.fromdate) || !string.IsNullOrEmpty(transactionRequest.todate))
                {
                    if (!string.IsNullOrEmpty(transactionRequest.fromdate) && !string.IsNullOrEmpty(transactionRequest.todate))
                    {
                        transactionRequest.fromdate = Convert.ToDateTime(transactionRequest.fromdate).ToString("yyyy-MM-dd");
                        transactionRequest.todate = Convert.ToDateTime(transactionRequest.todate).ToString("yyyy-MM-dd");
                        result = (from u in _dbContext.Users.Where(u => u.ObjectId == transactionRequest.OperatorId)
                                  join o in _dbContext.OperatorUserMapper on u.Id equals o.UserId
                                  join p in _dbContext.PaymentTransaction on o.LocationId equals p.LocationId
                                  join l in _dbContext.Locations on p.LocationId equals l.Id
                                  join cs in _dbContext.ChargingSessions on p.ChargingSessionId equals cs.Id
                                  select new GetTransaction
                                  {
                                      Id = p.Id,
                                      TotalAmount = p.TotalAmount,
                                      Remark = p.Remark,
                                      CreatedOn = DateTime.SpecifyKind(p.CreatedOn, DateTimeKind.Utc),
                                      LocationName = l.LocationName,
                                      VIN = p.VIN,
                                      Duration="",
                                      RFID = p.RFID,
                                      UnitCost = _dbContext.PricePlan.Where(x => x.Id == p.PricePlanId).Select(y => y.Price).FirstOrDefault(),
                                      SalesTax = p.SalesTax,
                                      TransactionFee = p.TransactionFee,
                                      Tax = p.Tax,
                                      GracePeriod = p.GracePeriod,
                                      ConsumedEnergy = p.ConsumedEnergy,
                                      ConsumedTime = p.ConsumedTime,
                                      PaymentStatus = p.PaymentStatus,
                                      ModifiedOn = DateTime.SpecifyKind(p.ModifiedOn, DateTimeKind.Utc),
                                      StartTime=cs.StartTime,
                                      EndTime=cs.EndTime,
                                  }).ToList<GetTransaction>();
                        result = result != null ? result.OrderByDescending(x => x.ModifiedOn).ToList() : result;
                        if (result != null)
                        {
                            if (!string.IsNullOrEmpty(transactionRequest.fromdate))
                            {
                                result = result.Where(o => Convert.ToDateTime(o.CreatedOn) >= Convert.ToDateTime(transactionRequest.fromdate) && Convert.ToDateTime(o.CreatedOn) <= Convert.ToDateTime(transactionRequest.todate)).ToList();
                            }
                        }
                    }
                }
                else
                {
                    result = (from u in _dbContext.Users.Where(u => u.ObjectId == transactionRequest.OperatorId)
                              join o in _dbContext.OperatorUserMapper on u.Id equals o.UserId
                              join p in _dbContext.PaymentTransaction on o.LocationId equals p.LocationId
                              join l in _dbContext.Locations on p.LocationId equals l.Id
                              join cs in _dbContext.ChargingSessions on p.ChargingSessionId equals cs.Id
                              select new GetTransaction
                              {
                                  Id = p.Id,
                                  TotalAmount = p.TotalAmount,
                                  Remark = p.Remark,
                                  CreatedOn = DateTime.SpecifyKind(p.CreatedOn, DateTimeKind.Utc),
                                  LocationName = l.LocationName,
                                  Duration="",
                                  UnitCost = _dbContext.PricePlan.Where(x=>x.Id==p.PricePlanId).Select(y=>y.Price).FirstOrDefault(),
                                  VIN = p.VIN,
                                  RFID = p.RFID,
                                  SalesTax = p.SalesTax,
                                  TransactionFee = p.TransactionFee,
                                  Tax = p.Tax,
                                  GracePeriod = p.GracePeriod,
                                  ConsumedEnergy = p.ConsumedEnergy,
                                  ConsumedTime = p.ConsumedTime,
                                  PaymentStatus = p.PaymentStatus,
                                  ModifiedOn = DateTime.SpecifyKind(p.ModifiedOn, DateTimeKind.Utc),
                                  StartTime = cs.StartTime,
                                  EndTime = cs.EndTime,
                              }).ToList<GetTransaction>();
                    result = result != null ? result.OrderByDescending(x => x.ModifiedOn).ToList() : result;

                }

                if (result.Count > 0)
                {
                    foreach (var s in result)
                    {

                        if (s.EndTime.HasValue && s.StartTime.HasValue)
                        {
                            System.TimeSpan diff1 = (TimeSpan)(s.EndTime - s.StartTime);
                            int total_seconds = (int)diff1.TotalSeconds;
                            int hours = total_seconds / (60 * 60);
                            int remaining_seconds = total_seconds - hours * (60 * 60);
                            int minutes = remaining_seconds / 60;
                            int seconds = remaining_seconds % 60;

                            s.Duration = string.Format("{0:#00}:{1:#00}:{2:#00}", hours, minutes, seconds);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return result;
        }

		async Task<List<GetTransaction>> ITransationRepository.GetAllTransaction(AllTransactionRequest transactionRequest)
		{
			List<GetTransaction> result = new List<GetTransaction>();
			AllTransactionResponse transactionrepo = new AllTransactionResponse();
			try
			{
                List<long> locationList = await _locationRepository.GetAllLocationIdByObjectId();
                if (!string.IsNullOrEmpty(transactionRequest.fromdate) || !string.IsNullOrEmpty(transactionRequest.todate))
				{
					if (!string.IsNullOrEmpty(transactionRequest.fromdate) && !string.IsNullOrEmpty(transactionRequest.todate))
					{
						//transactionRequest.fromdate = Convert.ToDateTime(transactionRequest.fromdate).ToString("yyyy-MM-dd");
						//transactionRequest.todate = Convert.ToDateTime(transactionRequest.todate).ToString("yyyy-MM-dd");
						var fromdate = DateTime.Parse(transactionRequest.fromdate.Split('T')[0]+ "T00:00:00Z").ToUniversalTime();
						var todate = DateTime.Parse(transactionRequest.todate.Split('T')[0] + "T23:59:59Z").ToUniversalTime();

						result = (from l in _dbContext.Locations.Where(x => locationList.Contains(x.Id))
								  join p in _dbContext.PaymentTransaction.Where(o=> o.CreatedOn >= fromdate && o.CreatedOn <= todate) on l.Id equals p.LocationId
								  join cs in _dbContext.ChargingSessions on p.ChargingSessionId equals cs.Id
								  join vr in _dbContext.VehicleRFID on cs.RfId equals vr.Name
								  join v in _dbContext.Vehicle on vr.VehicleId equals v.Id
								  select new GetTransaction
								  {
									  Id = p.Id,
									  TotalAmount = p.TotalAmount,
									  Remark = p.Remark,
									  CreatedOn = DateTime.SpecifyKind(p.CreatedOn, DateTimeKind.Utc),
									  LocationName = l.LocationName,
									  VIN = p.VIN,
									  Duration = "",
									  RFID = p.RFID,
									  UnitCost = _dbContext.PricePlan.Where(x => x.Id == p.PricePlanId).Select(y => y.Price).FirstOrDefault(),
									  SalesTax = p.SalesTax,
									  TransactionFee = p.TransactionFee,
									  Tax = p.Tax,
									  GracePeriod = p.GracePeriod,
									  ConsumedEnergy = p.ConsumedEnergy,
									  ConsumedTime = p.ConsumedTime,
									  PaymentStatus = p.PaymentStatus,
									  ModifiedOn = DateTime.SpecifyKind(p.ModifiedOn, DateTimeKind.Utc),
									  StartTime = cs.StartTime,
									  EndTime = cs.EndTime,
									  AssetId = v.AssetId == null ? null : v.AssetId.ToString(),
									  Department = v.Department == null ? null : v.Department.ToString(),
								  }).ToList<GetTransaction>();
						result = result != null ? result.OrderByDescending(x => x.ModifiedOn).ToList() : result;
						//if (result != null)
						//{
						//	if (!string.IsNullOrEmpty(transactionRequest.fromdate))
						//	{
						//		result = result.Where(o => Convert.ToDateTime(o.CreatedOn) >= Convert.ToDateTime(transactionRequest.fromdate) && Convert.ToDateTime(o.CreatedOn) <= Convert.ToDateTime(transactionRequest.todate)).ToList();
						//	}
						//}
					}
				}
				else
				{       
                    result = (from l in _dbContext.Locations.Where(x => locationList.Contains(x.Id))
                              join p in _dbContext.PaymentTransaction on l.Id equals p.LocationId
                              join cs in _dbContext.ChargingSessions on p.ChargingSessionId equals cs.Id
                              join vr in _dbContext.VehicleRFID on cs.RfId equals vr.Name
                              join v in _dbContext.Vehicle on vr.VehicleId equals v.Id
                              select new GetTransaction
                              {
                                  Id = p.Id,
                                  TotalAmount = p.TotalAmount,
                                  Remark = p.Remark,
                                  CreatedOn = DateTime.SpecifyKind(p.CreatedOn, DateTimeKind.Utc),
                                  LocationName = l.LocationName,
                                  Duration = "",
                                  UnitCost = _dbContext.PricePlan.Where(x => x.Id == p.PricePlanId).Select(y => y.Price).FirstOrDefault(),
                                  VIN = p.VIN,
                                  RFID = p.RFID,
                                  SalesTax = p.SalesTax,
                                  TransactionFee = p.TransactionFee,
                                  Tax = p.Tax,
                                  GracePeriod = p.GracePeriod,
                                  ConsumedEnergy = p.ConsumedEnergy,
                                  ConsumedTime = p.ConsumedTime,
                                  PaymentStatus = p.PaymentStatus,
                                  ModifiedOn = DateTime.SpecifyKind(p.ModifiedOn, DateTimeKind.Utc),
                                  StartTime = cs.StartTime,
                                  EndTime = cs.EndTime,
                                  AssetId = v.AssetId == null ? null : v.AssetId.ToString(),
                                  Department = v.Department == null ? null : v.Department.ToString(),
                              }).ToList<GetTransaction>();
                    result = result != null ? result.OrderByDescending(x => x.ModifiedOn).ToList() : result;

                }

				if (result.Count > 0)
				{
					foreach (var s in result)
					{

						if (s.EndTime.HasValue && s.StartTime.HasValue)
						{
							System.TimeSpan diff1 = (TimeSpan)(s.EndTime - s.StartTime);
							int total_seconds = (int)diff1.TotalSeconds;
							int hours = total_seconds / (60 * 60);
							int remaining_seconds = total_seconds - hours * (60 * 60);
							int minutes = remaining_seconds / 60;
							int seconds = remaining_seconds % 60;

							s.Duration = string.Format("{0:#00}:{1:#00}:{2:#00}", hours, minutes, seconds);
						}
					}
				}
			}
			catch (Exception ex)
			{
			}
			return result;
		}
	}
}
