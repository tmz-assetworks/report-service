using ReportService.Core.PagingHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportService.Core.Response
{
    public class TransationResponse
    {
        public TransationResponse()
        {
            data = new List<AllTransation>();
        }
        public int StatusCode { get; set; }
        public string StatusMessage { get; set; }
        public List<AllTransation> data { get; set; }
    }

    public class TransationReportList
    {
        public int Id { get; set; }
        public int? CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string PricingPlanName { get; set; }
        public int CurrencyId { get; set; }
        public DateTime? ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public DateTime? CreatedOn { get; set; }
        public float Price { get; set; }

    }
    public class MonthlyTransation
    {
        public float MontlyPrice { get; set; }
        public string MonthYear { get; set; }
        public string svalue { get; set; }

    }
    public class YearlyTransation
    {
        public float YearlyPrice { get; set; }
        public string Year { get; set; }

    }

    public class TransationRequest
    {
        public string? OperatorId { get; set; }
        public List<int> locationId { get; set; }
        public string? Duration { get; set; }

    }
    public class AllTransation
    {
        public List<MonthlyTransation> monthlydata { get; set; }
        public List<YearlyTransation> yearlydata { get; set; }

    }

    public class AllTransactionRequest : QueryStringParameters
    {
        public string? OperatorId { get; set; }
        public bool? IsExport { get; set; }
        public List<int> locationId { get; set; }
        public string? Duration { get; set; }

    }

    public class AllTransactionResponse
    {
        public int? StatusCode { get; set; }
        public string? StatusMessage { get; set; }
        public List<GetTransaction> data { get; set; }
        public PaginationResponse paginationResponse { get; set; }
    }
    public partial class GetTransaction
    {
        public long Id { get; set; }
        public string CustomerName { get; set; }
        public float Price { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
