using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eQ.Gold.Vista.API.Entities
{
    [Table("image_details")]
    public class ImageDetail
    {
        public const string PartyReferenceType = "Party";
        public const string ProductReferenceType = "Product";
        public const string ProductGroupReferenceType = "ProductGroup";

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("imd_id")]
        public int ImdId { get; set; }

        [Required]
        [Column("imd_ref_no")]
        public int RefNo { get; set; }

        [Required]
        [StringLength(50)]
        [Column("imd_ref_type")]
        public string RefType { get; set; }

        // Store file path (make sure DB column is VARCHAR(MAX))
        [Column("imd_image")]
        public string? ImagePath { get; set; }

        [Column("imd_format")]
        public string? Format { get; set; }

        [Required]
        [Column("imd_created_by")]
        public int CreatedBy { get; set; }

        [Required]
        [Column("imd_created_on")]
        public DateTime CreatedOn { get; set; }
    }
}
