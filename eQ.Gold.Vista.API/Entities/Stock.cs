using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eQ.Gold.Vista.API.Entities
{
    [Table("stock")]
    public class Stock
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("stk_id")]
        public long StkId { get; set; }

        [Required]
        [Column("stk_product_id")]
        public int StkProductId { get; set; }

        [Column("stk_uom_id")]
        public int? StkUomId { get; set; }

        [Column("stk_ref_finance_year_id")]
        public int? StkRefFinanceYearId { get; set; }

        [Required]
        [Column("stk_old_quantity", TypeName = "decimal(18,3)")]
        public decimal StkOldQuantity { get; set; } = 0;

        [Required]
        [Column("stk_purchase_quantity", TypeName = "decimal(18,3)")]
        public decimal StkPurchaseQuantity { get; set; } = 0;

        [Required]
        [Column("stk_sales_quantity", TypeName = "decimal(18,3)")]
        public decimal StkSalesQuantity { get; set; } = 0;

        [Required]
        [Column("stk_purchase_return_quantity", TypeName = "decimal(18,3)")]
        public decimal StkPurchaseReturnQuantity { get; set; } = 0;

        [Required]
        [Column("stk_sales_return_quantity", TypeName = "decimal(18,3)")]
        public decimal StkSalesReturnQuantity { get; set; } = 0;

        [Required]
        [Column("stk_correction_quantity", TypeName = "decimal(18,3)")]
        public decimal StkCorrectionQuantity { get; set; } = 0;

        [Column("stk_ref_no")]
        public long StkRefNo { get; set; }

        [Required]
        [StringLength(50)]
        [Column("stk_transaction_type")]
        public string StkTransactionType { get; set; } = string.Empty;

        [Column("stk_party_id")]
        public int? StkPartyId { get; set; }

        [Column("stk_product_rate", TypeName = "decimal(18,2)")]
        public decimal? StkProductRate { get; set; }

        [Required]
        [Column("stk_branch_id")]
        public int StkBranchId { get; set; }

        [Column("stk_created_by")]
        public int? StkCreatedBy { get; set; }

        [Required]
        [Column("stk_created_date")]
        public DateTime StkCreatedDate { get; set; } = DateTime.Now;

        [Column("stk_modified_by")]
        public int? StkModifiedBy { get; set; }

        [Column("stk_modified_date")]
        public DateTime? StkModifiedDate { get; set; }
    }
}