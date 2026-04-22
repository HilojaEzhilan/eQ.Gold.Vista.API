using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eQ.Gold.Vista.API.Entities
{
    [Table("branch")]
    public class Branch
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("brn_id")]
        public int BrnId { get; set; }

        [StringLength(200)]
        [Column("brn_name")]
        public string? BrnName { get; set; }

        [StringLength(50)]
        [Column("brn_code")]
        public string? BrnCode { get; set; }

        [Column("brn_stall_name")]
        public string? BrnStallName { get; set; }

        [StringLength(50)]
        [Column("brn_contact_no")]
        public string? BrnContactNo { get; set; }

        [StringLength(50)]
        [Column("brn_gst_no")]
        public string? BrnGstNo { get; set; }

        [StringLength(50)]
        [Column("brn_pan_no")]
        public string? BrnPanNo { get; set; }

        [Column("brn_is_default")]
        public bool? BrnIsDefault { get; set; }

        [Column("brn_is_active")]
        public bool? BrnIsActive { get; set; }

        [Column("brn_is_gst_bill")]
        public bool? BrnIsGstBill { get; set; }
    }
}
