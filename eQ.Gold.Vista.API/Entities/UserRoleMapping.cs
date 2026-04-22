using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eQ.Gold.Vista.API.Entities
{
    [Table("user_role_mapping")]
    public class UserRoleMapping
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("urm_id")]
        public int UrmId { get; set; }

        [Required]
        [Column("urm_unique_identifier")]
        public Guid UrmUniqueIdentifier { get; set; }

        [Required]
        [Column("urm_user_id")]
        public int UrmUserId { get; set; }

        [Required]
        [Column("urm_user_role_id")]
        public int UrmUserRoleId { get; set; }

        [Required]
        [Column("urm_is_active")]
        public bool UrmIsActive { get; set; }

        [Required]
        [Column("urm_active")]
        public bool UrmActive { get; set; }

        [Column("urm_is_edited")]
        public bool? UrmIsEdited { get; set; }

        [Column("urm_is_editable")]
        public bool? UrmIsEditable { get; set; }

        [Column("urm_edited_data_reference")]
        public int? UrmEditedDataReference { get; set; }

        [Required]
        [Column("urm_data_group_id")]
        public Guid UrmDataGroupId { get; set; }

        [Required]
        [Column("urm_created_by")]
        public int UrmCreatedBy { get; set; }

        [Required]
        [Column("urm_created_on")]
        public DateTime UrmCreatedOn { get; set; }

        [Column("urm_modified_by")]
        public int? UrmModifiedBy { get; set; }

        [Column("urm_modified_on")]
        public DateTime? UrmModifiedOn { get; set; }
    }
}
