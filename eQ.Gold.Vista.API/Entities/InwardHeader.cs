using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eQ.Gold.Vista.API.Entities
{
    [Table("inward_header")]
    public class InwardHeader
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("iwh_id")]
        public long IwhId { get; set; }

        [Required]
        [Column("iwh_no")]
        public int IwhNo { get; set; }

        [Required]
        [Column("iwh_date")]
        public DateTime IwhDate { get; set; }

        [Required]
        [StringLength(250)]
        [Column("iwh_tag_no")]
        public string IwhTagNo { get; set; } = string.Empty;

        [Column("iwh_FullNo")]
        public string iwhFullNo { get; set; }
        [Required]
        [Column("iwh_party_id")]
        public long IwhPartyId { get; set; }

        [StringLength(50)]
        [Column("iwh_reference_no")]
        public string? IwhReferenceNo { get; set; }

        [Column("iwh_branch_id")]
        public int? IwhBranchId { get; set; }
        [Required]
        [Column("iwh_FinanceYearId")]
        public int? iwhFinanceYearId { get; set; }

        [StringLength(500)]
        [Column("iwh_remarks")]
        public string? IwhRemarks { get; set; }

        [Required]
        [StringLength(20)]
        [Column("iwh_status")]
        public string IwhStatus { get; set; } = "Draft";

        [Required]
        [Column("iwh_is_active")]
        public bool IwhIsActive { get; set; }

        [Required]
        [Column("iwh_created_by")]
        public int IwhCreatedBy { get; set; }

        [Required]
        [Column("iwh_created_date")]
        public DateTime IwhCreatedDate { get; set; }

        [Column("iwh_modified_by")]
        public int? IwhModifiedBy { get; set; }

        [Column("iwh_modified_date")]
        public DateTime? IwhModifiedDate { get; set; }

        public virtual ICollection<InwardDetail>? InwardDetails { get; set; }
    }
}