using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eQ.Gold.Vista.API.Entities
{
    [Table("product")]
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("product_id")]
        public int ProductId { get; set; }

        [StringLength(25)]
        [Column("product_code")]
        public string? ProductCode { get; set; }

        [Column("product_group_id")]
        public int? ProductGroupId { get; set; }

        [Required]
        [StringLength(150)]
        [Column("product_name")]
        public string ProductName { get; set; } = string.Empty;

        [StringLength(75)]
        [Column("product_short_name")]
        public string? ProductShortName { get; set; }

        [StringLength(255)]
        [Column("product_description")]
        public string? ProductDescription { get; set; }

        [Column("product_price_per_unit", TypeName = "decimal(10,2)")]
        public decimal? ProductPricePerUnit { get; set; }

        [Column("product_vat_per_unit", TypeName = "decimal(10,2)")]
        public decimal? ProductVATPerUnit { get; set; }

        [Required]
        [Column("product_active")]
        public bool ProductActive { get; set; }

        [Required]
        [StringLength(50)]
        [Column("product_created_by")]
        public string ProductCreatedBy { get; set; } = string.Empty;

        [Required]
        [Column("product_created_date")]
        public DateTime ProductCreatedDate { get; set; }

        [StringLength(50)]
        [Column("product_modified_by")]
        public string? ProductModifiedBy { get; set; }

        [Column("product_modified_date")]
        public DateTime? ProductModifiedDate { get; set; }

        [Column("product_taxtemplateId")]
        public int? ProductTaxTemplateId { get; set; }

        [Column("product_uom")]
        public string? product_uom { get; set; }

        [NotMapped]
        public string? ProductImagePath { get; set; }

        [NotMapped]
        public string? ProductGroupName { get; set; }
    }
}