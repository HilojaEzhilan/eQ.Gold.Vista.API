using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace eQ.Gold.Vista.API.Entities
{
    [Table("sales_detail")]
    public class salesDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("sid_detail_id")]
        public long sidDetailId { get; set; }

        [Required]
        [Column("sid_header_id")]
        public long sidHeaderId { get; set; }
        [StringLength(250)]
        [Column("sid_serial_no")]
        public string? sidSerialNo { get; set; }

        [Required]
        [Column("sid_item_category_id")]
        public int sidItemCategoryId { get; set; }

        [Required]
        [Column("sid_item_type_id")]
        public int sidItemTypeId { get; set; }

        [Required]
        [Column("sid_purity_id")]
        public int sidPurityId { get; set; }

        [Column("sid_purity_percent", TypeName = "decimal(12,4)")]
        public decimal? sidPurityPercent { get; set; }

        [Required]
        [Column("sid_is_old_gold")]
        public int sidIsOldGold { get; set; }

        [StringLength(500)]
        [Column("sid_description")]
        public string? sidDescription { get; set; }


        [Column("sid_gramns", TypeName = "decimal(18,3)")]
        public decimal? sidGramns { get; set; }

        [Column("sid_grams_value", TypeName = "decimal(18,3)")]
        public decimal? sidGramsValue { get; set; }

        [Column("sid_wastage_percentage", TypeName = "decimal(18,3)")]
        public decimal? siWastagePercentage { get; set; }

        [Column("sid_wastage_grams", TypeName = "decimal(18,3)")]
        public decimal? sidWastageGrams { get; set; }

        [Column("sid_making_percenatage", TypeName = "decimal(18,3)")]
        public decimal? sidMakingPercenatage { get; set; }

        [Column("sid_making_charges", TypeName = "decimal(18,3)")]
        public decimal? sidMakingCharges { get; set; }

        [Column("sid_gst_percentage", TypeName = "decimal(18,3)")]
        public decimal? sidGstPercentage { get; set; }

        [Column("sid_gst_value", TypeName = "decimal(18,3)")]
        public decimal? sidGstValue { get; set; }

        [Column("sid_net_amount", TypeName = "decimal(18,3)")]
        public decimal? sidNetAmount { get; set; }

        [Column("sid_making_per_gram", TypeName = "decimal(18,3)")]
        public decimal? sidmakingpergram { get; set; }

        [Column("sid_gross_amount", TypeName = "decimal(18,3)")]
        public decimal? sidgrossamount { get; set; }

        [Column("sid_gross_weight", TypeName = "decimal(18,3)")]
        public decimal? sidGrossWeight { get; set; }

        [Column("sid_stone_weight", TypeName = "decimal(18,3)")]
        public decimal? sidStoneWeight { get; set; }

        [Column("sid_dust_weight", TypeName = "decimal(18,3)")]
        public decimal? sidDustWeight { get; set; }

        [Column("sid_less_weight", TypeName = "decimal(18,3)")]
        public decimal? sidLessWeight { get; set; }

        [Required]
        [Column("sid_net_weight", TypeName = "decimal(18,3)")]
        public decimal sidNetWeight { get; set; }

        [Column("sid_pure_weight", TypeName = "decimal(18,3)")]
        public decimal? sidPureWeight { get; set; }
        [Column("sid_inward_id")]
        public int sidInwardId { get; set; }
        [Required]
        [Column("sid_quantity")]
        public int sidQuantity { get; set; } = 1;

        [Column("sid_uom_id")]
        public int? sidUomId { get; set; }

        [Column("sid_rate_per_gram", TypeName = "decimal(18,3)")]
        public decimal? sidRatePerGram { get; set; }

        [Column("sid_item_value", TypeName = "decimal(18,3)")]
        public decimal? sidItemValue { get; set; }

        [StringLength(250)]
        [Column("sid_image_path")]
        public string? sidImagePath { get; set; }

        [Column("sid_FinanceYearId")]
        public int? sidFinanceYearId { get; set; }

        [Required]
        [Column("sid_created_by")]
        public int sidCreatedBy { get; set; }

        [Required]
        [Column("sid_created_date")]
        public DateTime sidCreatedDate { get; set; }

        [Column("sid_modified_by")]
        public int? sidModifiedBy { get; set; }

        [Column("sid_modified_date")]
        public DateTime? sidModifiedDate { get; set; }

        [ForeignKey("sidHeaderId")]
        [JsonIgnore]
        public virtual salesHeader? salesHeader { get; set; }
    }
}