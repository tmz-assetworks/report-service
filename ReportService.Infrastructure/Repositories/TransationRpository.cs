using Microsoft.EntityFrameworkCore;
using ReportService.Core.Entities;
using ReportService.Core.Repository;
using ReportService.Core.Repository.Base;
using ReportService.Core.Response;
using ReportService.Helper;
using ReportService.Infrastructure.DBContext;
using ReportService.Infrastructure.Helper;
using ReportService.Infrastructure.Repositories.Repository;
using Serilog;
using System.Globalization;
using System.Net;

namespace ReportService.Infrastructure.Repositories
{
    public class TransationRpository : OcppRepository<PaymentTransaction>, ITransationRepository
    {
        private readonly TokenBase _tokenBase;
        private readonly ILocationRepository _locationRepository;
        public TransationRpository(dbContext dbContext, ILocationRepository locationRepository, TokenBase token) : base(dbContext, token)
        {
            _tokenBase = token;
            _locationRepository = locationRepository;
        }

        Task<TransationResponse> ITransationRepository.GetTransation(TransationRequest request)
        {
            var response = new TransationResponse();

            try
            {
                if (string.IsNullOrEmpty(request.OperatorId))
                    return Task.FromResult(BuildEmptyResponse(response));

                // Materialize once (fix DataReader issue)
                var locations = _dbContext.Locations.ToList();
                var payments = _dbContext.PaymentTransaction.ToList();
                var users = _dbContext.Users.ToList();
                var operatorMaps = _dbContext.OperatorUserMapper.ToList();

                bool isAdmin = string.Equals(_tokenBase.getRole(), "admin", StringComparison.OrdinalIgnoreCase);

                var dataSource = isAdmin
                    ? locations.Join(payments, l => l.Id, p => p.LocationId, (l, p) => new { p })
                    : users.Where(x => x.ObjectId == request.OperatorId)
                           .Join(operatorMaps, u => u.Id, op => op.UserId, (u, op) => new { op })
                           .Join(payments, opp => opp.op.LocationId, p => p.LocationId, (opp, p) => new { p });

                var monthlies = GetMonthly(dataSource);
                var yearlyes = GetYearly(dataSource);

                response.data = new List<AllTransation>
                              {
                                  new AllTransation
                                  {
                                      monthlydata = monthlies,
                                      yearlydata = yearlyes
                                  }
                              };

                return Task.FromResult(
                    (monthlies.Count > 0 || yearlyes.Count > 0)
                     ? BuildSuccessResponse(response)
                     : BuildEmptyResponse(response)
        );
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occurred in GetTransation");
                response.StatusMessage = APIConstant.RequestStatus;
                response.StatusCode = (int)HttpStatusCode.BadRequest;
                response.data = new List<AllTransation>();
                return Task.FromResult(response);
            }
        }


        private List<MonthlyTransation> GetMonthly(IEnumerable<dynamic> source)
        {
            return source
                .GroupBy(y => new
                {
                    y.p.CreatedOn.Month,
                    y.p.CreatedOn.Year
                })
                .Select(n => new MonthlyTransation
                {
                    MontlyPrice = n.Sum(x => (float)x.p.TotalAmount),

                    MonthYear = n.Select(r => r.p.CreatedOn.ToString(APIConstant.DateFormat1))
                                 .DefaultIfEmpty(string.Empty)
                                 .Min() + " " + n.Key.Year,

                    svalue = n.Min(r => r.p.CreatedOn.ToString(APIConstant.DateFormat)) ?? string.Empty
                })
                .OrderBy(t => t.svalue)
                .ToList();
        }

        private List<YearlyTransation> GetYearly(IEnumerable<dynamic> source)
        {
            return source
                .GroupBy(y => new
                {
                    y.p.CreatedOn.Year
                })
                .Select(n => new YearlyTransation
                {
                    YearlyPrice = n.Sum(x => (float)x.p.TotalAmount), // ✅ FIX

                    Year = n.Key.Year.ToString()
                })
                .OrderBy(t => t.Year)
                .ToList();
        }

        private TransationResponse BuildSuccessResponse(TransationResponse response)
        {
            response.StatusMessage = APIConstant.RecordFound;
            response.StatusCode = (int)HttpStatusCode.OK;
            return response;
        }

        private TransationResponse BuildEmptyResponse(TransationResponse response)
        {
            response.StatusMessage = APIConstant.RecordNotFound;
            response.StatusCode = (int)HttpStatusCode.OK;
            response.data = new List<AllTransation>();
            return response;
        }

        Task<TransationResponse> ITransationRepository.GetCostData(TransationRequest transationRequest)
        {
            var response = new TransationResponse();

            if (string.IsNullOrEmpty(transationRequest.OperatorId))
            {
                response.StatusMessage = APIConstant.RecordNotFound;
                response.StatusCode = (int)HttpStatusCode.OK;
                return Task.FromResult(response);
            }
            try
            {
                DateTime cutoffDate;
                DateTime now = DateTime.UtcNow;
                switch (transationRequest.Duration)
                {
                    case "90": // last 3 months
                        cutoffDate = now.AddMonths(-3);
                        break;

                    case "30": // current month
                        cutoffDate = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
                        break;

                    case "7": // last 7 days
                        cutoffDate = now.AddDays(-7);
                        break;

                    case "1": // last 24 hours
                        cutoffDate = now.AddHours(-24);
                        break;

                    default:
                        throw new ArgumentException("Invalid duration. Use 'month', '7', or '24'.");
                }

                var role = _tokenBase.getRole().ToLower();
                var monthlyTransactions = role == "admin"
                    ? GetAdminMonthlyTransactions(cutoffDate, transationRequest)
                    : GetOperatorMonthlyTransactions(transationRequest, cutoffDate);

                if (monthlyTransactions.Count>0)
                {
                    response.data = new List<AllTransation>
                    {
                            new AllTransation { monthlydata = monthlyTransactions }
                    };
                    response.StatusMessage = APIConstant.RecordFound;
                }
                else
                {
                    // Optional: Provide empty default data if no records found
                    var defaultMonthly = new List<MonthlyTransation>
                    {
                        new MonthlyTransation { MonthYear = DateTime.Now.ToString(APIConstant.DateFormat2), MontlyPrice = 0.00f, svalue = "0" }
                    };

                    response.data = new List<AllTransation>
                    {
                        new AllTransation { monthlydata = defaultMonthly }
                    };
                    response.StatusMessage = APIConstant.RecordNotFound;
                }

                response.StatusCode = (int)HttpStatusCode.OK;
            }
            catch (Exception)
            {
                response.StatusMessage = APIConstant.RequestStatus;
                response.StatusCode = (int)HttpStatusCode.BadRequest;
                response.data = new List<AllTransation>();
            }

            return Task.FromResult(response);
        }

        private List<MonthlyTransation> GetAdminMonthlyTransactions(DateTime cutoffDate, TransationRequest transationRequest)
        {
            var query = _dbContext.Locations.AsQueryable();

            // Handle location ID filtering
            if (transationRequest.locationId != null && transationRequest.locationId.Count > 0)
            {
                query = query.Where(loc => transationRequest.locationId.Contains((int)loc.Id));
            }

            // Perform database-side join and grouping
            var groupedData = query.Join(_dbContext.PaymentTransaction,
                      location => location.Id,
                      transaction => transaction.LocationId,
                      (location, transaction) => new { location, transaction })
                .Where(x => x.transaction.CreatedOn >= cutoffDate)
                .GroupBy(x => new
                {
                    x.transaction.CreatedOn.Year,
                    x.transaction.CreatedOn.Month
                })
                .Select(g => new
                {
                    Total = g.Sum(x => x.transaction.TotalAmount),
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    MinDate = g.Min(x => x.transaction.CreatedOn)
                })
                .AsEnumerable() // fetch data into memory
                .Select(g => new MonthlyTransation
                {
                    MontlyPrice = (float)g.Total,
                    MonthYear = g.MinDate.ToString(APIConstant.DateFormat1) + " " + g.Year.ToString(),
                    svalue = g.MinDate.ToString(APIConstant.DateFormat)
                })
                .OrderBy(t => t.svalue)
                .ToList();

            return groupedData;
        }

        private List<MonthlyTransation> GetOperatorMonthlyTransactions(TransationRequest request, DateTime cutoffDate)
        {
            var userTransactionsQuery = _dbContext.Users
           .Where(x => x.ObjectId == request.OperatorId)
           .Join(_dbContext.OperatorUserMapper,
                 u => u.Id,
                 op => op.UserId,
                 (u, op) => new { u, op })
           .Join(_dbContext.PaymentTransaction,
                 opp => opp.op.LocationId,
                 py => py.LocationId,
                 (opp, py) => new { opp, py });

            if (request.locationId != null && request.locationId.Count > 0)
            {
                userTransactionsQuery = userTransactionsQuery
                    .Where(x => x.py.CreatedOn >= cutoffDate && request.locationId.Contains((int)x.py.LocationId));
            }
            else
            {
                userTransactionsQuery = userTransactionsQuery
                    .Where(x => x.py.CreatedOn >= cutoffDate);
            }

            // Materialize the query into memory first
            var userTransactions = userTransactionsQuery.AsEnumerable();

            var monthlyResults = userTransactions
                .GroupBy(y => new
                {
                    y.py.CreatedOn.Month,
                    y.py.CreatedOn.Year
                })
                .Select(n => new MonthlyTransation
                {
                    MontlyPrice = (float)n.Sum(x => x.py.TotalAmount),
                    MonthYear = n.Min(r => r.py.CreatedOn.ToString(APIConstant.DateFormat1)) + " " + n.Key.Year.ToString(),
                    svalue = n.Min(r => r.py.CreatedOn.ToString(APIConstant.DateFormat)) ?? string.Empty
                })
                .OrderBy(t => t.svalue)
                .ToList();

            return monthlyResults;
        }


        async Task<List<GetTransaction>> ITransationRepository.GetAllTransaction(AllTransactionRequest allTransactionRequest)
        {
            List<GetTransaction> result = new List<GetTransaction>();
            var response = new TransationResponse();
            try
            {
                // 1. Fetch operator's allowed locations
                List<long> baseLocations = await _locationRepository.GetAllLocationIdByObjectId();
                List<long> allowedLocations = baseLocations;

                // 2. Apply locationId filter (convert int -> long)
                if (allTransactionRequest.locationId != null && allTransactionRequest.locationId.Count > 0)
                {
                    var validUserLoc = allTransactionRequest.locationId
                        .Where(x => x > 0)
                        .Select(x => (long)x)
                        .ToList();

                    if (validUserLoc.Count > 0)
                    {
                        allowedLocations = baseLocations
                            .Where(x => validUserLoc.Contains(x))
                            .ToList();
                    }
                }

                // 3. Date handling (supports date-only or full timestamp)
                bool hasDate =
                    !string.IsNullOrWhiteSpace(allTransactionRequest.fromdate) &&
                    !string.IsNullOrWhiteSpace(allTransactionRequest.todate);

                DateTime? fromUtc = null;
                DateTime? toUtc = null;

                if (hasDate)
                {
                    if (!DateTimeOffset.TryParse(
                    allTransactionRequest.fromdate,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.AssumeUniversal,
                    out var fromDto))
                    {
                        throw new ArgumentException($"Invalid fromdate: {allTransactionRequest.fromdate}");
                    }

                    if (!DateTimeOffset.TryParse(
                            allTransactionRequest.todate,
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.AssumeUniversal,
                            out var toDto))
                    {
                        throw new ArgumentException($"Invalid todate: {allTransactionRequest.todate}");
                    }

                    DateTime fromLocal = fromDto.UtcDateTime;
                    DateTime toLocal = toDto.UtcDateTime;

                    // Handle date-only inputs (same behavior preserved)
                    if ((allTransactionRequest.fromdate ?? string.Empty).Length <= 10)
                        fromLocal = fromLocal.Date;

                    if ((allTransactionRequest.todate ?? string.Empty).Length <= 10)
                        toLocal = toLocal.Date.AddDays(1).AddSeconds(-1);

                    fromUtc = fromLocal;
                    toUtc = toLocal;
                }

                // 4. Base query
                var query =
                        from l in _dbContext.Locations
                        join p in _dbContext.PaymentTransaction on l.Id equals p.LocationId
                        join cs in _dbContext.ChargingSessions on p.ChargingSessionId equals cs.Id
                        join ch in _dbContext.Charger on cs.ChargerId equals ch.Id
                        join vr in _dbContext.VehicleRFID on cs.RfId equals vr.Name
                        join v in _dbContext.Vehicle on vr.VehicleId equals v.Id
                        join d in _dbContext.Department on v.Department equals d.DepartmentName into deptGroup
                        from d in deptGroup.DefaultIfEmpty()
                        where allowedLocations.Contains(l.Id)
                        select new { l, p, cs, v, ch, d };

                // 2. Apply date filter (directly on PaymentTransaction.CreatedOn)
                if (hasDate)
                {
                    query = query.Where(x => x.p.CreatedOn >= fromUtc && x.p.CreatedOn <= toUtc);
                }


                // 7. Select DTO
                query = query.OrderByDescending(x => x.p.ModifiedOn);
                var rawData = await query.ToListAsync();

                // 5. Projection to DTO (no SpecifyKind inside EF query)
                foreach (var x in rawData)
                {
                    var unitCost = _dbContext.PricePlan.Where(pp => pp.Id == x.p.PricePlanId).Select(pp => pp.Price).FirstOrDefault();
                    var depRate = x.d?.DeptkWhRate ?? 0;
                    var energyString = x.p.ConsumedEnergy?.Replace("kWh", "").Trim();
                    var consumedEnergy = decimal.TryParse(energyString, out var energy) ? energy : 0m;
                    var depCost = consumedEnergy * depRate;
                    var totalAmount = x.p.TotalAmount + depCost;
                    var item = new GetTransaction
                    {
                        Id = x.p.Id,
                        TotalAmount = totalAmount,
                        Remark = x.p.Remark,
                        CreatedOn = x.p.CreatedOn,
                        ModifiedOn = x.p.ModifiedOn,
                        LocationName = x.l.LocationName,
                        VIN = x.p.VIN,
                        RFID = x.p.RFID,
                        Duration = "",
                        UnitCost = unitCost,
                        DepCost = depCost,
                        SalesTax = x.p.SalesTax,
                        TransactionFee = x.p.TransactionFee,
                        Tax = x.p.Tax,
                        GracePeriod = x.p.GracePeriod,
                        ConsumedEnergy = x.p.ConsumedEnergy,
                        ConsumedTime = x.p.ConsumedTime,
                        PaymentStatus = x.p.PaymentStatus,
                        StartTime = x.cs.StartTime,
                        EndTime = x.cs.EndTime,
                        AssetId = x.v.AssetId?.ToString(),
                        Department = x.v.Department?.ToString(),
                        ChargerAssetId = x.ch.AssetId,
                        ChargeBoxID = x.ch.ChargeBoxId,
                        PeakKw=x.cs.PeakKw
                    };

                    result.Add(item);
                }

                // 8. After fetch: set DateTimeKind and calculate duration
                foreach (var s in result)
                {
                    if (s.CreatedOn.Kind == DateTimeKind.Unspecified)
                        s.CreatedOn = DateTime.SpecifyKind(s.CreatedOn, DateTimeKind.Utc);

                    if (s.ModifiedOn.Kind == DateTimeKind.Unspecified)
                        s.ModifiedOn = DateTime.SpecifyKind(s.ModifiedOn, DateTimeKind.Utc);

                    if (s.StartTime.HasValue && s.EndTime.HasValue)
                    {
                        var diff = s.EndTime.Value - s.StartTime.Value;
                        s.Duration = string.Format("{0:00}:{1:00}:{2:00}",
                            diff.Hours, diff.Minutes, diff.Seconds);
                    }
                }

            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in GetAllTransaction");
                response.StatusMessage = APIConstant.RequestStatus;
                response.StatusCode = (int)HttpStatusCode.BadRequest;
                response.data = new List<AllTransation>();
            }

            return result;
        }

    }
}
