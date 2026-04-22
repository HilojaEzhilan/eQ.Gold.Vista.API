using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eQ.Gold.Vista.API.Entities
{
    [Table("app_configuration")]
    public class AppConfiguration
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("cnf_id")]
        public int CnfId { get; set; }

        [Required]
        [MaxLength(150)]
        [Column("cnf_key")]
        public string CnfKey { get; set; } = null!;

        [Column("cnf_value")]
        public string? CnfValue { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("cnf_dataType")]
        public string CnfDataType { get; set; } = null!;

        [MaxLength(255)]
        [Column("cnf_description")]
        public string? CnfDescription { get; set; }

        [Required]
        [Column("cnf_isActive")]
        public bool CnfIsActive { get; set; } = true;

        [Required]
        [Column("cnf_createdOn")]
        public DateTime CnfCreatedOn { get; set; }

        [Column("cnf_modifiedOn")]
        public DateTime? CnfModifiedOn { get; set; }

        [Column("cnf_digit")]
        public int? CnfDigit { get; set; }

        [Column("cnf_productionunitid")]
        public int? CnfProductionUnitId { get; set; }
    }
}