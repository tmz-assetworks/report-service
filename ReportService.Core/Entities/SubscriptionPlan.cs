using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace ReportService.Core.Entities
{
    [DataContract]
    public partial class SubscriptionPlan
    {
        public long Id { get; set; }
        public long CustomerId { get; set; }
        public string SubscriptionPlanName { get; set; }
        public long CurrencyId { get; set; }

        public long UnitId { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
        public long? SubscriptionsGroupId { get; set; }
        //public virtual PriceType PriceType { get; set; }

        public long PriceTypeId { get; set; }

        public string SubscriptionsDetails { get; set; }
        public double Price { get; set; }
        public bool IsActive { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
    }
}
