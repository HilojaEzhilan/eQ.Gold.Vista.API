using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eQ.Gold.Vista.API.Entities
{
    [Table("finance_year")]
    public class FinanceYear
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("fy_id")]
        public int FyId { get; set; }

        [StringLength(30)]
        [Column("fy_duration")]
        public string? FyDuration { get; set; }

        [StringLength(30)]
        [Column("fy_short_code")]
        public string? fyShortCode { get; set; }
        

    }
}
