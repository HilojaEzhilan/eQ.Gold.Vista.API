using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace eQ.Gold.Vista.API.Entities
{
    [Table("bank")]
    public class PartyBankDetail
    {
        public const string PartyReferenceType = "PARTY";

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("bnk_id")]
        public int PartyBankDetailId { get; set; }

        [StringLength(250)]
        [Column("bnk_name")]
        public string? BankName { get; set; }

        [StringLength(150)]
        [Column("bnk_branch_name")]
        public string? BranchName { get; set; }

        [StringLength(150)]
        [Column("bnk_ifsc")]
        public string? Ifsc { get; set; }

        [StringLength(150)]
        [Column("bnk_account_no")]
        public string? AccountNo { get; set; }

        [StringLength(50)]
        [Column("bnk_account_type")]
        public string? AccountType { get; set; }

        [StringLength(50)]
        [Column("bnk_account_micr_code")]
        public string? MicrCode { get; set; }

        [StringLength(250)]
        [Column("bnk_remarks")]
        public string? Remarks { get; set; }

        [Column("bnk_ref_no")]
        public int? PartyId { get; set; }

        [StringLength(50)]
        [Column("bnk_ref_type")]
        public string? RefType { get; set; }

        [Column("bnk_is_default")]
        public bool? IsDefault { get; set; }

        [Column("bnk_sno")]
        public int? SerialNo { get; set; }

        [Required]
        [Column("bnk_unique_identifier")]
        public Guid UniqueIdentifier { get; set; }

        [Required]
        [Column("bnk_is_active")]
        public bool IsActive { get; set; }

        [Required]
        [Column("bnk_active")]
        public bool Active { get; set; }

        [Column("bnk_is_edited")]
        public bool? IsEdited { get; set; }

        [Column("bnk_edited_data_reference")]
        public int? EditedDataReference { get; set; }

        [Column("bnk_data_group_id")]
        public Guid? DataGroupId { get; set; }

        [Required]
        [Column("bnk_created_by")]
        public int CreatedBy { get; set; }

        [Required]
        [Column("bnk_created_on")]
        public DateTime CreatedOn { get; set; }

        [Column("bnk_modified_by")]
        public int? ModifiedBy { get; set; }

        [Column("bnk_modified_on")]
        public DateTime? ModifiedOn { get; set; }

        [ForeignKey(nameof(PartyId))]
        [JsonIgnore]
        public Party? Party { get; set; }
    }
}
