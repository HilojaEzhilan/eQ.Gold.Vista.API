using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace eQ.Gold.Vista.API.Entities
{
    [Table("contact_details")]
    public class PartyContactDetail
    {
        public const string PartyReferenceType = "PARTY";

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("cnd_id")]
        public int PartyContactDetailId { get; set; }

        [Column("cnd_sno")]
        public int? SerialNo { get; set; }

        [Column("cnd_name")]
        public string? Name { get; set; }

        [StringLength(250)]
        [Column("cnd_address1")]
        public string? Address1 { get; set; }

        [StringLength(250)]
        [Column("cnd_address2")]
        public string? Address2 { get; set; }

        [StringLength(250)]
        [Column("cnd_address3")]
        public string? Address3 { get; set; }

        [StringLength(150)]
        [Column("cnd_city")]
        public string? City { get; set; }

        [StringLength(150)]
        [Column("cnd_state")]
        public string? State { get; set; }

        [StringLength(50)]
        [Column("cnd_zip_code")]
        public string? ZipCode { get; set; }

        [StringLength(100)]
        [Column("cnd_phone")]
        public string? Phone { get; set; }

        [StringLength(100)]
        [Column("cnd_mobile")]
        public string? Mobile { get; set; }

        [StringLength(100)]
        [Column("cnd_fax")]
        public string? Fax { get; set; }

        [StringLength(100)]
        [Column("cnd_email")]
        public string? Email { get; set; }

        [StringLength(150)]
        [Column("cnd_contact_person")]
        public string? ContactPerson { get; set; }

        [StringLength(150)]
        [Column("cnd_contact_person_phone_no")]
        public string? ContactPersonPhoneNo { get; set; }

        [Column("cnd_ref_no")]
        public int? PartyId { get; set; }

        [StringLength(50)]
        [Column("cnd_ref_type")]
        public string? RefType { get; set; }

        [Column("cnd_is_default")]
        public bool? IsDefault { get; set; }

        [Required]
        [Column("cnd_unique_identifier")]
        public Guid UniqueIdentifier { get; set; }

        [Required]
        [Column("cnd_is_active")]
        public bool IsActive { get; set; }

        [Required]
        [Column("cnd_active")]
        public bool Active { get; set; }

        [Column("cnd_is_edited")]
        public bool? IsEdited { get; set; }

        [Column("cnd_edited_data_reference")]
        public int? EditedDataReference { get; set; }

        [Column("cnd_data_group_id")]
        public Guid? DataGroupId { get; set; }

        [Required]
        [Column("cnd_created_by")]
        public int CreatedBy { get; set; }

        [Required]
        [Column("cnd_created_on")]
        public DateTime CreatedOn { get; set; }

        [Column("cnd_modified_by")]
        public int? ModifiedBy { get; set; }

        [Column("cnd_modified_on")]
        public DateTime? ModifiedOn { get; set; }

        [ForeignKey(nameof(PartyId))]
        [JsonIgnore]
        public Party? Party { get; set; }
    }
}
