using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eQ.Gold.Vista.API.Entities
{
    [Table("sales_header")]
    public class salesHeader
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("sih_id")]
        public long sihId { get; set; }

        [Required]
        [Column("sih_no")]
        public int sihNo { get; set; }

        [Required]
        [Column("sih_date")]
        public DateTime sihDate { get; set; }

        [Required]
        [StringLength(250)]
        [Column("sih_tag_no")]
        public string sihTagNo { get; set; } = string.Empty;

        [Column("sih_FullNo")]
        public string sihFullNo { get; set; }
        [Required]
        [Column("sih_party_id")]
        public long sihPartyId { get; set; }

        [Required]
        [Column("sih_inward_id")]
        public int sihInwardId { get; set; }

        [StringLength(50)]
        [Column("sih_reference_no")]
        public string? sihReferenceNo { get; set; }

        [Column("sih_branch_id")]
        public int? sihBranchId { get; set; }
        [Required]
        [Column("sih_FinanceYearId")]
        public int? sihFinanceYearId { get; set; }

        [StringLength(500)]
        [Column("sih_remarks")]
        public string? sihRemarks { get; set; }
        [StringLength(500)]
        [Column("sih_billingaddress")]
        public string? sihBillingAddress { get; set; }
        [StringLength(500)]
        [Column("sih_shippingaddress")]
        public string? sihShippingAddress { get; set; }
        [StringLength(500)]
        [Column("sih_gstno")]
        public string? sihGstNo { get; set; }
        [StringLength(500)]
        [Column("sih_panno")]
        public string? sihPanNo { get; set; }
        [StringLength(500)]
        [Column("sih_phoneno")]
        public string? sihPhoneNo { get; set; }
        [Required]
        [StringLength(20)]
        [Column("sih_status")]
        public string sihStatus { get; set; } = "Draft";

        [Required]
        [Column("sih_is_active")]
        public bool sihIsActive { get; set; }

        [Required]
        [Column("sih_created_by")]
        public int sihCreatedBy { get; set; }

        [Required]
        [Column("sih_created_date")]
        public DateTime sihCreatedDate { get; set; }

        [Column("sih_modified_by")]
        public int? sihModifiedBy { get; set; }

        [Column("sih_modified_date")]
        public DateTime? sihModifiedDate { get; set; }

        public virtual ICollection<salesDetail>? salesDetails { get; set; }
    }
}