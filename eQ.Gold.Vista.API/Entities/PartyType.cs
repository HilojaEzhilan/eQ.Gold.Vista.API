using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eQ.Gold.Vista.API.Entities
{
    [Table("party_type")]
    public class PartyType
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ptt_id")]
        public int PttId { get; set; }

        [Column("ptt_name")]
        [StringLength(50)]
        public string? PttName { get; set; }

        [Column("ptt_code")]
        [StringLength(50)]
        public string? PttCode { get; set; }

        [Column("ptt_short_name")]
        [StringLength(50)]
        public string? PttShortName { get; set; }

        [Column("ptt_description")]
        [StringLength(500)]
        public string? PttDescription { get; set; }

        [Required]
        [Column("ptt_unique_identifier")]
        public Guid PttUniqueIdentifier { get; set; }

        [Column("ptt_is_active")]
        public bool? PttIsActive { get; set; }

        [Required]
        [Column("ptt_active")]
        public bool PttActive { get; set; }

        [Column("ptt_is_edited")]
        public bool? PttIsEdited { get; set; }

        [Column("ptt_edited_data_reference")]
        public int? PttEditedDataReference { get; set; }

        [Column("ptt_data_group_id")]
        public Guid? PttDataGroupId { get; set; }

        [Required]
        [Column("ptt_created_by")]
        public int PttCreatedBy { get; set; }

        [Required]
        [Column("ptt_created_on")]
        public DateTime PttCreatedOn { get; set; }

        [Column("ptt_modified_by")]
        public int? PttModifiedBy { get; set; }

        [Column("ptt_modified_on")]
        public DateTime? PttModifiedOn { get; set; }
    }
}
