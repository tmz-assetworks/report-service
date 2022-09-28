using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace ReportService.Core.Entities
{
    [DataContract]
    public partial class SubscriptionPlan
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CustomerId { get; set; }

        public string CustomerName { get; set; }
        public string SubscriptionPlanName { get; set; }
        public string Description { get; set; }
        public int CurrencyId { get; set; }

        public DateTime ValidFrom { get; set; }

        public DateTime ValidTo { get; set; }

        public int StatusId { get; set; }
        public int SubscriptionsGroupId { get; set; }
        public DateTime CreatedOn { get; set; }
        public int Price { get; set; }

        public string SubscriptionsDetails { get; set; }
        public string SubscriptionsValue { get; set; }
    }
}
