using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eQ.Gold.Vista.API.Entities
{
    [Table("product_group")]
    public class ProductGroup
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("product_group_id")]
        public int ProductGroupId { get; set; }

        [Required]
        [StringLength(100)]
        [Column("product_group_code")]
        public string ProductGroupCode { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Column("product_group_name")]
        public string ProductGroupName { get; set; } = string.Empty;

        [StringLength(75)]
        [Column("product_group_short_name")]
        public string? ProductGroupShortName { get; set; }

        [StringLength(255)]
        [Column("product_group_description")]
        public string? ProductGroupDescription { get; set; }

        [Column("product_group_display_order")]
        public short? ProductGroupDisplayOrder { get; set; }

        [Required]
        [Column("product_group_active")]
        public bool ProductGroupActive { get; set; }

        [Required]
        [Column("product_group_created_by")]
        public int ProductGroupCreatedBy { get; set; }

        [Required]
        [Column("product_group_created_on")]
        public DateTime ProductGroupCreatedOn { get; set; }

        [Column("product_group_modified_by")]
        public int? ProductGroupModifiedBy { get; set; }

        [Column("product_group_modified_on")]
        public DateTime? ProductGroupModifiedOn { get; set; }

        //[Column("brand_id")]
        //public int? BrandId { get; set; }

        [NotMapped]
        public string? ProductImagePath { get; set; }
    }
}
