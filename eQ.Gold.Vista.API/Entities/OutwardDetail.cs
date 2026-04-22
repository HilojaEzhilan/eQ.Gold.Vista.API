using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace eQ.Gold.Vista.API.Entities
{
    [Table("outward_detail")]
    public class OutwardDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("owd_detail_id")]
        public long owd_detail_id { get; set; }

        [Required]
        [Column("owd_header_id")]
        public long owd_header_id { get; set; }

        [Required]
        [Column("owd_inward_detail_id")]
        public long owd_inward_detail_id { get; set; }

        [StringLength(500)]
        [Column("owd_serial_no")]
        public string? owd_serial_no { get; set; }

        [Required]
        [Column("owd_item_category_id")]
        public int owd_item_category_id { get; set; }

        [Required]
        [Column("owd_item_type_id")]
        public int owd_item_type_id { get; set; }

        [Required]
        [Column("owd_purity_id")]
        public int owd_purity_id { get; set; }

        [Column("owd_purity_percent", TypeName = "decimal(12,4)")]
        public decimal? owd_purity_percent { get; set; }

        [Required]
        [Column("owd_is_old_gold")]
        public int owd_is_old_gold { get; set; }

        [Required]
        [Column("owd_quantity")]
        public int owd_quantity { get; set; } = 1;

        [Column("owd_uom_id")]
        public int? owd_uom_id { get; set; }

        [StringLength(500)]
        [Column("owd_description")]
        public string? owd_description { get; set; }

        [Column("owd_grams", TypeName = "decimal(18,3)")]
        public decimal? owd_grams { get; set; }

        [Column("owd_stone_weight", TypeName = "decimal(18,3)")]
        public decimal? owd_stone_weight { get; set; }

        [Column("owd_dust_weight", TypeName = "decimal(18,3)")]
        public decimal? owd_dust_weight { get; set; }

        [Column("owd_less_weight", TypeName = "decimal(18,3)")]
        public decimal? owd_less_weight { get; set; }

        [Column("owd_gross_weight", TypeName = "decimal(18,3)")]
        public decimal? owd_gross_weight { get; set; }

        [Column("owd_wastage_percentage", TypeName = "decimal(18,3)")]
        public decimal? owd_wastage_percentage { get; set; }

        [Column("owd_wastage_grams", TypeName = "decimal(18,3)")]
        public decimal? owd_wastage_grams { get; set; }

        [Required]
        [Column("owd_net_weight", TypeName = "decimal(18,3)")]
        public decimal owd_net_weight { get; set; } = 0;

        [Column("owd_grams_value", TypeName = "decimal(18,3)")]
        public decimal? owd_grams_value { get; set; }

        [Column("owd_making_percentage", TypeName = "decimal(18,3)")]
        public decimal? owd_making_percentage { get; set; }

        [Column("owd_making_per_gram", TypeName = "decimal(18,3)")]
        public decimal? owd_making_per_gram { get; set; }

        [Column("owd_making_charges", TypeName = "decimal(18,3)")]
        public decimal? owd_making_charges { get; set; }

        [Column("owd_gross_amount", TypeName = "decimal(18,3)")]
        public decimal? owd_gross_amount { get; set; }

        [Column("owd_gst_percentage", TypeName = "decimal(18,3)")]
        public decimal? owd_gst_percentage { get; set; }

        [Column("owd_gst_value", TypeName = "decimal(18,3)")]
        public decimal? owd_gst_value { get; set; }

        [Column("owd_net_amount", TypeName = "decimal(18,3)")]
        public decimal? owd_net_amount { get; set; }

        [Column("owd_rate_per_gram", TypeName = "decimal(18,3)")]
        public decimal? owd_rate_per_gram { get; set; }

        [Column("owd_pure_weight", TypeName = "decimal(18,3)")]
        public decimal? owd_pure_weight { get; set; }

        [Column("owd_item_value", TypeName = "decimal(18,3)")]
        public decimal? owd_item_value { get; set; }

        [StringLength(250)]
        [Column("owd_image_path")]
        public string? owd_image_path { get; set; }

        [Column("owd_issue_weight", TypeName = "decimal(18,3)")]
        public decimal? owd_issue_weight { get; set; }

        [Column("owd_received_weight", TypeName = "decimal(18,3)")]
        public decimal? owd_received_weight { get; set; }

        [Column("owd_expected_balance_weight", TypeName = "decimal(18,3)")]
        public decimal? owd_expected_balance_weight { get; set; }

        [Column("owd_loss_weight", TypeName = "decimal(18,3)")]
        public decimal? owd_loss_weight { get; set; }

        [Column("owd_excess_weight", TypeName = "decimal(18,3)")]
        public decimal? owd_excess_weight { get; set; }

        [StringLength(100)]
        [Column("owd_tag_no")]
        public string? owd_tag_no { get; set; }

        [Required]
        [Column("owd_finance_year_id")]
        public int owd_finance_year_id { get; set; }

        [Required]
        [Column("owd_branch_id")]
        public int owd_branch_id { get; set; }

        [Required]
        [Column("owd_created_by")]
        public int owd_created_by { get; set; }

        [Required]
        [Column("owd_created_date")]
        public DateTime owd_created_date { get; set; }

        [Column("owd_modified_by")]
        public int? owd_modified_by { get; set; }

        [Column("owd_modified_date")]
        public DateTime? owd_modified_date { get; set; }

        [ForeignKey(nameof(owd_header_id))]
        [JsonIgnore]
        public virtual OutwardHeader? outward_header { get; set; }
    }
}
