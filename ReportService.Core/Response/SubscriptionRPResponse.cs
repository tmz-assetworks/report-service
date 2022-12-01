using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ReportService.Core.Entities;
using ReportService.Core.PagingHelper;
using Nest;

namespace ReportService.Core.Response
{
    public class SubscriptionRPResponse
    {
        public SubscriptionRPResponse()
        {
            data = new List<Alldata>();
        }
        public int StatusCode { get; set; }
        public string StatusMessage { get; set; }
        public List<Alldata> data { get; set; }
    }

    public class SubscriptionReportList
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
    public class MonthlySubscription
    {
        public float MontlyPrice { get; set; }
        public string MonthYear { get; set; }
        public string svalue { get; set; }

    }
    public class YearlySubscription
    {
        public float YearlyPrice { get; set; }
        public string Year { get; set; }

    }
    public class SubscriptionType
    {
        public float SubPrice { get; set; }
        public string SubType { get; set; }

    }

    public class SubscriptionRequest
    {
        public string? OperatorId { get; set; }
        public List<int> locationId { get; set; }
        public string? Duration { get; set; }

    }
    public class Alldata
    {
        public List<MonthlySubscription> monthlydata { get; set; }
        public List<YearlySubscription> yearlydata { get; set; }
        public List<SubscriptionType> datatype { get; set; }

    }
    public class AllSubscriptionRequest: QueryStringParameters
    {
        public string? OperatorId { get; set; }
        public bool? IsExport { get; set; }
        public List<int> locationId { get; set; }
        public string? Duration { get; set; }

    }

    public class AllSubscriptionResponse
    {
        public int? StatusCode { get; set; }
        public string? StatusMessage { get; set; }
        public List<GetSubscription> data { get; set; }
        public PaginationResponse paginationResponse { get; set; }
    }
    public partial class GetSubscription
    {
        public long Id { get; set; }
        public string CustomerName { get; set; }
        public string PricingPlanName { get; set; }
        public float Price { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
