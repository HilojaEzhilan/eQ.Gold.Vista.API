using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eQ.Gold.Vista.API.Entities
{
    [Table("user")]
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("usr_id")]
        public int UsrId { get; set; }

        [Required]
        [Column("usr_unique_identifier")]
        public Guid UsrUniqueIdentifier { get; set; }

        [Column("usr_employee_id")]
        public int? UsrEmployeeId { get; set; }

        [Required]
        [StringLength(250)]
        [Column("usr_name")]
        public string UsrName { get; set; } = string.Empty;

        [Required]
        [StringLength(250)]
        [Column("usr_password")]
        public string UsrPassword { get; set; } = string.Empty;

        [Column("usr_mobile")]
        public long? UsrMobile { get; set; }

        [StringLength(250)]
        [Column("usr_email")]
        public string? UsrEmail { get; set; }

        [Column("usr_image")]
        public byte[]? UsrImage { get; set; }

        [StringLength(250)]
        [Column("usr_format")]
        public string? UsrFormat { get; set; }

        [Required]
        [Column("usr_is_active")]
        public bool UsrIsActive { get; set; }

        [Required]
        [Column("usr_active")]
        public bool UsrActive { get; set; }

        [Column("usr_is_edited")]
        public bool? UsrIsEdited { get; set; }

        [Column("usr_is_editable")]
        public bool? UsrIsEditable { get; set; }

        [Column("usr_edited_data_reference")]
        public int? UsrEditedDataReference { get; set; }

        [Required]
        [Column("usr_data_group_id")]
        public Guid UsrDataGroupId { get; set; }

        [Required]
        [Column("usr_created_by")]
        public int UsrCreatedBy { get; set; }

        [Required]
        [Column("usr_created_on")]
        public DateTime UsrCreatedOn { get; set; }

        [Column("usr_modified_by")]
        public int? UsrModifiedBy { get; set; }

        [Column("usr_modified_on")]
        public DateTime? UsrModifiedOn { get; set; }

        [Column("usr_is_approver")]
        public bool? UsrIsApprover { get; set; }

        [Column("usr_type")]
        public int? UsrType { get; set; }

        [Column("usr_associate_id")]
        public int? UsrAssociateId { get; set; }

        [Column("usr_otp")]
        public int? UsrOtp { get; set; }

        [Column("usr_all_branch_eligible")]
        public bool? UsrAllBranchEligible { get; set; }

        [Column("usr_branch_id")]
        public int? UsrBranchId { get; set; }
    }
}
