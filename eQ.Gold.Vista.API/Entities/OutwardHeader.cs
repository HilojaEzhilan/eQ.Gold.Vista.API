using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eQ.Gold.Vista.API.Entities
{
    [Table("outward_header")]
    public class OutwardHeader
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("owh_id")]
        public long owh_id { get; set; }

        [Column("owh_no")]
        public int owh_no { get; set; } 


        [Required]
        [StringLength(30)]
        [Column("owh_FullNo")]
        public string owh_FullNo { get; set; } = string.Empty; 

        [Required]
        [Column("owh_date")]
        public DateTime owh_date { get; set; }

        [StringLength(250)]
        [Column("owh_tag_no")]
        public string? owh_tag_no { get; set; }

        [Required]
        [Column("owh_party_id")]
        public long owh_party_id { get; set; }

        [Required]
        [StringLength(50)]
        [Column("owh_transaction_type")]
        public string owh_transaction_type { get; set; } = "GoldsmithOutward";

        [Required]
        [Column("owh_inward_no")]
        public long owh_inward_no { get; set; }

        [StringLength(50)]
        [Column("owh_reference_no")]
        public string? owh_reference_no { get; set; }

        [StringLength(500)]
        [Column("owh_remarks")]
        public string? owh_remarks { get; set; }

        [Required]
        [StringLength(20)]
        [Column("owh_status")]
        public string owh_status { get; set; } = "Draft";

        [Required]
        [Column("owh_is_active")]
        public bool owh_is_active { get; set; } = true;

        [Required]
        [Column("owh_finance_year_id")]
        public int owh_finance_year_id { get; set; }

        [Required]
        [Column("owh_branch_id")]
        public int owh_branch_id { get; set; }

        [Required]
        [Column("owh_created_by")]
        public int owh_created_by { get; set; }

        [Required]
        [Column("owh_created_date")]
        public DateTime owh_created_date { get; set; }

        [Column("owh_modified_by")]
        public int? owh_modified_by { get; set; }

        [Column("owh_modified_date")]
        public DateTime? owh_modified_date { get; set; }

        public virtual ICollection<OutwardDetail> outward_detail { get; set; } = new List<OutwardDetail>();
    }
}
