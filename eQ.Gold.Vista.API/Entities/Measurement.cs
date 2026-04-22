using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eQ.Gold.Vista.API.Entities
{
    [Table("measurement")]
    public class Measurement
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("msr_id")]
        public int MsrId { get; set; }

        [Required]
        [StringLength(50)]
        [Column("msr_name")]
        public string MsrName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Column("msr_short_name")]
        public string MsrShortName { get; set; } = string.Empty;

        [Required]
        [Column("msr_is_base")]
        public bool MsrIsBase { get; set; }

        [Required]
        [Column("msr_equivalent_value_with_base", TypeName = "decimal(15,10)")]
        public decimal MsrEquivalentValueWithBase { get; set; }

        [Column("msr_is_varied")]
        public bool? MsrIsVaried { get; set; }

        [Required]
        [Column("msr_description")]
        public string MsrDescription { get; set; } = string.Empty;

        [Required]
        [Column("msr_is_active")]
        public bool MsrIsActive { get; set; }

        [Required]
        [Column("msr_created_on")]
        public DateTime MsrCreatedOn { get; set; }

        [Required]
        [Column("msr_created_by")]
        public int MsrCreatedBy { get; set; }

        [Column("msr_modified_on")]
        public DateTime? MsrModifiedOn { get; set; }

        [Column("msr_modified_by")]
        public int? MsrModifiedBy { get; set; }
    }
}
