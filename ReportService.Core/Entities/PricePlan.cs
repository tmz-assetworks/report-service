using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ReportService.Core.Entities
{
    [DataContract]
    public partial class PricePlan
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public string PricingPlanName { get; set; }
        public string Description { get; set; }
        public int CurrencyId { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
        public int LevelId { get; set; }
        public int PriceTypeId { get; set; }
        public int UnitId { get; set; }
        public double Price { get; set; }
        public int ParkingFee { get; set; }
        public DateTime GracePeriod { get; set; }
        public int TransactionFees { get; set; }
        public double SalaryTax { get; set; }
        public double SalesTax { get; set; }
        public bool IsActive { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
    }
}
