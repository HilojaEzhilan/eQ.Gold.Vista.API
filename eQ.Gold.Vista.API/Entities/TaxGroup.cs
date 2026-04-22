using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eQ.Gold.Vista.API.Entities
{
    [Table("tax_group")]
    public class TaxGroup
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("txg_id")]
        public int TxgId { get; set; }

        [Required]
        [Column("txg_unique_identifier")]
        public Guid TxgUniqueIdentifier { get; set; }

        [Required]
        [StringLength(100)]
        [Column("txg_name")]
        public string TxgName { get; set; } = string.Empty;

        [StringLength(255)]
        [Column("txg_description")]
        public string? TxgDescription { get; set; }

        [Required]
        [Column("txg_is_active")]
        public bool TxgIsActive { get; set; }

        [Required]
        [Column("txg_active")]
        public bool TxgActive { get; set; }

        [Column("txg_is_edited")]
        public bool? TxgIsEdited { get; set; }

        [Column("txg_edited_data_reference")]
        public int? TxgEditedDataReference { get; set; }

        [Required]
        [Column("txg_data_group_id")]
        public Guid TxgDataGroupId { get; set; }

        [Required]
        [Column("txg_created_on")]
        public DateTime TxgCreatedOn { get; set; }

        [Required]
        [Column("txg_created_by")]
        public int TxgCreatedBy { get; set; }

        [Column("txg_modified_on")]
        public DateTime? TxgModifiedOn { get; set; }

        [Column("txg_modified_by")]
        public int? TxgModifiedBy { get; set; }
    }
}
