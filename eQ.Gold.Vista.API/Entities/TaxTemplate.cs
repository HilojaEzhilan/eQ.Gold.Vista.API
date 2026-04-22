using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eQ.Gold.Vista.API.Entities
{
    [Table("tax_template")]
    public class TaxTemplate
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("txt_id")]
        public int TxtId { get; set; }

        [Required]
        [Column("txt_unique_identifier")]
        public Guid TxtUniqueIdentifier { get; set; }

        [Required]
        [StringLength(100)]
        [Column("txt_name")]
        public string TxtName { get; set; } = string.Empty;

        [StringLength(255)]
        [Column("txt_description")]
        public string? TxtDescription { get; set; }

        [Required]
        [Column("txt_is_active")]
        public bool TxtIsActive { get; set; }

        [Required]
        [Column("txt_active")]
        public bool TxtActive { get; set; }

        [Column("txt_is_edited")]
        public bool? TxtIsEdited { get; set; }

        [Column("txt_edited_data_reference")]
        public int? TxtEditedDataReference { get; set; }

        [Required]
        [Column("txt_data_group_id")]
        public Guid TxtDataGroupId { get; set; }

        [Required]
        [Column("txt_created_on")]
        public DateTime TxtCreatedOn { get; set; }

        [Required]
        [Column("txt_created_by")]
        public int TxtCreatedBy { get; set; }

        [Column("txt_modified_on")]
        public DateTime? TxtModifiedOn { get; set; }

        [Column("txt_modified_by")]
        public int? TxtModifiedBy { get; set; }
    }
}
