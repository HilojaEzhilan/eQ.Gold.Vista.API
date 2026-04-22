using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eQ.Gold.Vista.API.Entities
{
    public class ProductImage
    {
        [Key]
        public int ProductImageId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Required]
        [StringLength(255)]
        public string ProductImagePath { get; set; } = string.Empty;

        public int? ProductImageDisplayOrder { get; set; }

        [Required]
        public bool ProductImageActive { get; set; } = true;

        [Required]
        public int ProductImageCreatedBy { get; set; }

        [Required]
        public DateTime ProductImageCreatedOn { get; set; } = DateTime.Now;

        public int? ProductImageModifiedBy { get; set; }

        public DateTime? ProductImageModifiedOn { get; set; }

        public int? ProductType { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product? Product { get; set; }
    }
}
