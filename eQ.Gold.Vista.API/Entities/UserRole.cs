using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eQ.Gold.Vista.API.Entities
{
    [Table("user_role")]
    public class UserRole
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("urr_id")]
        public int UrrId { get; set; }

        [Column("urr_unique_identifier")]
        public Guid? UrrUniqueIdentifier { get; set; }

        [Required]
        [StringLength(100)]
        [Column("urr_code")]
        public string UrrCode { get; set; } = string.Empty;

        [Required]
        [StringLength(250)]
        [Column("urr_name")]
        public string UrrName { get; set; } = string.Empty;

        [StringLength(100)]
        [Column("urr_short_name")]
        public string? UrrShortName { get; set; }

        [StringLength(250)]
        [Column("urr_description")]
        public string? UrrDescription { get; set; }

        [Required]
        [Column("urr_is_active")]
        public bool UrrIsActive { get; set; }

        [Required]
        [Column("urr_active")]
        public bool UrrActive { get; set; }

        [Column("urr_is_edited")]
        public bool? UrrIsEdited { get; set; }

        [Column("urr_is_editable")]
        public bool? UrrIsEditable { get; set; }

        [Column("urr_edited_data_reference")]
        public int? UrrEditedDataReference { get; set; }

        [Required]
        [Column("urr_data_group_id")]
        public Guid UrrDataGroupId { get; set; }

        [Required]
        [Column("urr_created_by")]
        public int UrrCreatedBy { get; set; }

        [Required]
        [Column("urr_created_on")]
        public DateTime UrrCreatedOn { get; set; }

        [Column("urr_modified_by")]
        public int? UrrModifiedBy { get; set; }

        [Column("urr_modified_on")]
        public DateTime? UrrModifiedOn { get; set; }
    }
}
