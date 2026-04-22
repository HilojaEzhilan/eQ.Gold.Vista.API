using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eQ.Gold.Vista.API.Entities
{
    [Table("tax_template_mapping")]
    public class TaxTemplateMapping
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ttm_id")]
        public int TtmId { get; set; }

        [Required]
        [Column("ttm_unique_identifier")]
        public Guid TtmUniqueIdentifier { get; set; }

        [Required]
        [Column("ttm_tax_template_id")]
        public int TtmTaxTemplateId { get; set; }

        [Required]
        [Column("ttm_tax_id")]
        public int TtmTaxId { get; set; }

        [Required]
        [Column("ttm_is_active")]
        public bool TtmIsActive { get; set; }

        [Required]
        [Column("ttm_active")]
        public bool TtmActive { get; set; }

        [Column("ttm_is_edited")]
        public bool? TtmIsEdited { get; set; }

        [Column("ttm_edited_data_reference")]
        public int? TtmEditedDataReference { get; set; }

        [Required]
        [Column("ttm_data_group_id")]
        public Guid TtmDataGroupId { get; set; }

        [Required]
        [Column("ttm_created_on")]
        public DateTime TtmCreatedOn { get; set; }

        [Required]
        [Column("ttm_created_by")]
        public int TtmCreatedBy { get; set; }

        [Column("ttm_modified_on")]
        public DateTime? TtmModifiedOn { get; set; }

        [Column("ttm_modified_by")]
        public int? TtmModifiedBy { get; set; }
    }
}
