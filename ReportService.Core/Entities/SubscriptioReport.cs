using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;
using System.Numerics;

namespace ReportService.Core.Entities
{
    [DataContract]
    public partial class SubscriptionTransationReport
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [DataMember(Name = "Id", EmitDefaultValue = false)]
        public int Id { get; set; }

        [DataMember(Name = "CustomerId", EmitDefaultValue = false)]
        public string CustomerId { get; set; }

        [DataMember(Name = "CustomerName", EmitDefaultValue = false)]
        [Column(TypeName = "nvarchar(50)")]
        public string CustomerName { get; set; }
        [DataMember(Name = "PricingPlanName", EmitDefaultValue = false)]
        [Column(TypeName = "nvarchar(50)")]
        public string PricingPlanName { get; set; }

        [DataMember(Name = "CurrencyId", EmitDefaultValue = false)]
        public int CurrencyId { get; set; }
        [DataMember(Name = "ValidFrom", EmitDefaultValue = false)]
        public DateTime ValidFrom { get; set; }
        [DataMember(Name = "ValidTo", EmitDefaultValue = false)]

        public DateTime ValidTo { get; set; }
        [DataMember(Name = "CreatedOn", EmitDefaultValue = false)]
        public DateTime CreatedOn { get; set; }
        [DataMember(Name = "Price", EmitDefaultValue = false)]
        public float Price { get; set; }
        public int PriceTypeId { get; set; }
        public int VechileId { get; set; }
        public int RfId { get; set; }
    }
}
