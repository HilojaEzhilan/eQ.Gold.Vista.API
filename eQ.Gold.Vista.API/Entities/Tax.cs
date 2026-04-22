using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eQ.Gold.Vista.API.Entities
{
    [Table("tax")]
    public class Tax
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("tax_id")]
        public int TaxId { get; set; }

        [Required]
        [Column("tax_unique_identifier")]
        public Guid TaxUniqueIdentifier { get; set; }

        [Required]
        [Column("tax_group_id")]
        public int TaxGroupId { get; set; }

        [Required]
        [StringLength(100)]
        [Column("tax_name")]
        public string TaxName { get; set; } = string.Empty;

        [StringLength(255)]
        [Column("tax_description")]
        public string? TaxDescription { get; set; }

        [Required]
        [Column("tax_percentage")]
        public double TaxPercentage { get; set; }

        [Required]
        [Column("tax_is_active")]
        public bool TaxIsActive { get; set; }

        [Required]
        [Column("tax_active")]
        public bool TaxActive { get; set; }

        [Column("tax_is_edited")]
        public bool? TaxIsEdited { get; set; }

        [Column("tax_edited_data_reference")]
        public int? TaxEditedDataReference { get; set; }

        [Required]
        [Column("tax_data_group_id")]
        public Guid TaxDataGroupId { get; set; }

        [Required]
        [Column("tax_created_on")]
        public DateTime TaxCreatedOn { get; set; }

        [Required]
        [Column("tax_created_by")]
        public int TaxCreatedBy { get; set; }

        [Column("tax_modified_on")]
        public DateTime? TaxModifiedOn { get; set; }

        [Column("tax_modified_by")]
        public int? TaxModifiedBy { get; set; }
    }
}
