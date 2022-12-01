using Nest;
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
    public partial class TransationReport
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [DataMember(Name = "Id", EmitDefaultValue = false)]
        public int Id { get; set; }

        [DataMember(Name = "ObjectId", EmitDefaultValue = false)]
        public string ObjectId { get; set; }

        [DataMember(Name = "CustomerName", EmitDefaultValue = false)]
        [Column(TypeName = "nvarchar(50)")]
        public string CustomerName { get; set; }
   
        [DataMember(Name = "ValidFrom", EmitDefaultValue = false)]
        public DateTime ValidFrom { get; set; }
        [DataMember(Name = "ValidTo", EmitDefaultValue = false)]

        public DateTime ValidTo { get; set; }
        [DataMember(Name = "CreatedOn", EmitDefaultValue = false)]
        public DateTime CreatedOn { get; set; }
        [DataMember(Name = "Price", EmitDefaultValue = false)]
        public float Price { get; set; }
        public int PriceTypeId { get; set; }

    }
}
