using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ReportService.Core.Entities
{
    [DataContract]
    public class ClientBillingConfiguration
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [DataMember(Name = "id", EmitDefaultValue = false)]
        public long Id { get; set; }

        [DataMember(Name = "customerId", EmitDefaultValue = false)]
        public long CustomerId { get; set; }

        [DataMember(Name = "PlanName", EmitDefaultValue = false)]
        public string? PlanName { get; set; }

        [DataMember(Name = "description", EmitDefaultValue = false)]
        public string? Description { get; set; }

        [DataMember(Name = "Price", EmitDefaultValue = false)]
        public double Price { get; set; }


        [DataMember(Name = "isActive", EmitDefaultValue = false)]

        public bool IsActive { get; set; }

        [DataMember(Name = "CreatedBy", EmitDefaultValue = false)]

        public string? CreatedBy { get; set; }

        [DataMember(Name = "CreatedOn", EmitDefaultValue = false)]

        public DateTime CreatedOn { get; set; }

        [DataMember(Name = "ModifiedBy", EmitDefaultValue = false)]

        public string? ModifiedBy { get; set; }

        [DataMember(Name = "ModifiedOn", EmitDefaultValue = false)]
        public DateTime ModifiedOn { get; set; }

        [DataMember(Name = "chargerTypeId", EmitDefaultValue = false)]
        public long? ChargerTypeId { get; set; }

        [DataMember(Name = "startMonth", EmitDefaultValue = false)]
        public int? StartMonth { get; set; }

        [DataMember(Name = "startYear", EmitDefaultValue = false)]
        public int? StartYear { get; set; }

        [DataMember(Name = "endMonth", EmitDefaultValue = false)]
        public int? EndMonth { get; set; }

        [DataMember(Name = "endYear", EmitDefaultValue = false)]
        public int? EndYear { get; set; }
    }
}
