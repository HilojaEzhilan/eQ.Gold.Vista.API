using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace eQ.Gold.Vista.API.Entities
{
    [Table("inward_detail")]
    public class InwardDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("iwd_detail_id")]
        public long IwdDetailId { get; set; }

        [Required]
        [Column("iwd_header_id")]
        public long IwdHeaderId { get; set; }

        [StringLength(500)]
        [Column("iwd_serial_no")]
        public string? IwdSerialNo { get; set; }

        [Required]
        [Column("iwd_item_category_id")]
        public int IwdItemCategoryId { get; set; }

        [Required]
        [Column("iwd_item_type_id")]
        public int IwdItemTypeId { get; set; }

        [Column("iwd_serial_detail_no")]
        public int iwdSerialDetailNo { get; set; }

        [Required]
        [Column("iwd_purity_id")]
        public int IwdPurityId { get; set; }

        [Column("iwd_purity_percent", TypeName = "decimal(12,4)")]
        public decimal? IwdPurityPercent { get; set; }

        [Required]
        [Column("iwd_is_old_gold")]
        public int IwdIsOldGold { get; set; }

        [StringLength(500)]
        [Column("iwd_description")]
        public string? IwdDescription { get; set; }

        [Column("iwd_gramns", TypeName = "decimal(18,3)")]
        public decimal? iwdGramns { get; set; }

        [Column("iwd_grams_value", TypeName = "decimal(18,3)")]
        public decimal? iwdGramsValue { get; set; }

        [Column("iwd_wastage_percentage", TypeName = "decimal(18,3)")]
        public decimal? siWastagePercentage { get; set; }

        [Column("iwd_wastage_grams", TypeName = "decimal(18,3)")]
        public decimal? iwdWastageGrams { get; set; }

        [Column("iwd_making_percenatage", TypeName = "decimal(18,3)")]
        public decimal? iwdMakingPercenatage { get; set; }

        [Column("iwd_making_charges", TypeName = "decimal(18,3)")]
        public decimal? iwdMakingCharges { get; set; }

        [Column("iwd_gst_percentage", TypeName = "decimal(18,3)")]
        public decimal? iwdGstPercentage { get; set; }

        [Column("iwd_gst_value", TypeName = "decimal(18,3)")]
        public decimal? iwdGstValue { get; set; }

        [Column("iwd_net_amount", TypeName = "decimal(18,3)")]
        public decimal? iwdNetAmount { get; set; }

        [Column("iwd_making_per_gram", TypeName = "decimal(18,3)")]
        public decimal? iwdmakingpergram { get; set; }

        [Column("iwd_gross_amount", TypeName = "decimal(18,3)")]
        public decimal? iwdgrossamount { get; set; }

        [Column("iwd_gross_weight", TypeName = "decimal(18,3)")]
        public decimal? IwdGrossWeight { get; set; }

        [Column("iwd_stone_weight", TypeName = "decimal(18,3)")]
        public decimal? IwdStoneWeight { get; set; }

        [Column("iwd_dust_weight", TypeName = "decimal(18,3)")]
        public decimal? IwdDustWeight { get; set; }

        [Column("iwd_less_weight", TypeName = "decimal(18,3)")]
        public decimal? IwdLessWeight { get; set; }

        [Required]
        [Column("iwd_net_weight", TypeName = "decimal(18,3)")]
        public decimal IwdNetWeight { get; set; }

        [Column("iwd_pure_weight", TypeName = "decimal(18,3)")]
        public decimal? IwdPureWeight { get; set; }

        [Required]
        [Column("iwd_quantity")]
        public int IwdQuantity { get; set; } = 1;

        [Column("iwd_uom_id")]
        public int? IwdUomId { get; set; }

        [Column("iwd_rate_per_gram", TypeName = "decimal(18,3)")]
        public decimal? IwdRatePerGram { get; set; }

        [Column("iwd_item_value", TypeName = "decimal(18,3)")]
        public decimal? IwdItemValue { get; set; }

        [StringLength(250)]
        [Column("iwd_image_path")]
        public string? IwdImagePath { get; set; }

        [Column("iwd_FinanceYearId")]
        public int? iwdFinanceYearId { get; set; }

        [Required]
        [Column("iwd_created_by")]
        public int IwdCreatedBy { get; set; }

        [Required]
        [Column("iwd_created_date")]
        public DateTime IwdCreatedDate { get; set; }

        [Column("iwd_modified_by")]
        public int? IwdModifiedBy { get; set; }

        [Column("iwd_modified_date")]
        public DateTime? IwdModifiedDate { get; set; }

        [ForeignKey("IwdHeaderId")]
        [JsonIgnore]
        public virtual InwardHeader? InwardHeader { get; set; }
    }
}