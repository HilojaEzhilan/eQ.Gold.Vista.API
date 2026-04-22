using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eQ.Gold.Vista.API.Entities
{
    [Table("party")]
    public class Party
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("pty_id")]
        public int PartyId { get; set; }

        [Required]
        [StringLength(25)]
        [Column("pty_code")]
        public string PartyCode { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        [Column("pty_name")]
        public string PartyName { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        [Column("pty_description")]
        public string PartyDescription { get; set; } = string.Empty;

        [Column("pty_type")]
        public int? PartyTypeId { get; set; }

        [StringLength(200)]
        [Column("pty_tin")]
        public string? PartyTin { get; set; }

        [StringLength(200)]
        [Column("pty_cst")]
        public string? PartyCst { get; set; }

        [StringLength(200)]
        [Column("pty_pan")]
        public string? PartyPan { get; set; }

        [StringLength(200)]
        [Column("pty_phone")]
        public string? PartyPhone { get; set; }

        [StringLength(200)]
        [Column("pty_mobile")]
        public string? PartyMobile { get; set; }

        [StringLength(200)]
        [Column("pty_fax")]
        public string? PartyFax { get; set; }

        [StringLength(200)]
        [Column("pty_email")]
        public string? PartyEmail { get; set; }

        [StringLength(200)]
        [Column("pty_web_site")]
        public string? PartyWebSite { get; set; }

        [StringLength(200)]
        [Column("pty_contact_person")]
        public string? PartyContactPerson { get; set; }

        [StringLength(200)]
        [Column("pty_contact_person_phone_no")]
        public string? PartyContactPersonPhoneNo { get; set; }

        [StringLength(200)]
        [Column("pty_gst_no")]
        public string? PartyGstNo { get; set; }

        [Column("pty_credit_dates")]
        public int? PartyCreditDates { get; set; }

        [Column("pty_payment_type")]
        public int? PartyPaymentType { get; set; }

        [StringLength(200)]
        [Column("pty_probation_gst_no")]
        public string? PartyProbationGstNo { get; set; }

        [Column("pty_image")]
        public byte[]? PartyImage { get; set; }

        [StringLength(100)]
        [Column("pty_format")]
        public string? PartyFormat { get; set; }

        [Required]
        [Column("pty_unique_identifier")]
        public Guid PartyUniqueIdentifier { get; set; }

        [Required]
        [Column("pty_is_active")]
        public bool PartyIsActive { get; set; }

        [Required]
        [Column("pty_active")]
        public bool PartyActive { get; set; }

        [Column("pty_is_edited")]
        public bool? PartyIsEdited { get; set; }

        [Column("pty_edited_data_reference")]
        public int? PartyEditedDataReference { get; set; }

        [Column("pty_data_group_id")]
        public Guid? PartyDataGroupId { get; set; }

        [Required]
        [Column("pty_created_by")]
        public int PartyCreatedBy { get; set; }

        [Required]
        [Column("pty_created_on")]
        public DateTime PartyCreatedOn { get; set; }

        [Column("pty_modified_by")]
        public int? PartyModifiedBy { get; set; }

        [Column("pty_modified_on")]
        public DateTime? PartyModifiedOn { get; set; }

        [Column("pty_party_type")]
        public int? PartyPartyType { get; set; }

        [Column("pty_invoice_print_count")]
        public int? PartyInvoicePrintCount { get; set; }

        [Column("pty_dc_print_count")]
        public int? PartyDcPrintCount { get; set; }

        [Column("pty_business_type")]
        public int? PartyBusinessType { get; set; }

        [Column("pty_billing_type")]
        public int? PartyBillingType { get; set; }

        [Column("pty_code_id")]
        public int? PartyCodeId { get; set; }

        [Column("pty_credit_limit")]
        public double? PartyCreditLimit { get; set; }

        [Column("pty_is_billed")]
        public bool? PartyIsBilled { get; set; }

        [Column("pty_is_un_billed")]
        public bool? PartyIsUnBilled { get; set; }

        [Column("pty_is_non_process")]
        public bool? PartyIsNonProcess { get; set; }

        [StringLength(50)]
        [Column("pty_state")]
        public string? PartyState { get; set; }

        [NotMapped]
        public string? PartyTypeName { get; set; }

        public ICollection<PartyBankDetail> PartyBankDetails { get; set; } = new List<PartyBankDetail>();
        public ICollection<PartyContactDetail> PartyContactDetails { get; set; } = new List<PartyContactDetail>();
        [NotMapped]
        public ICollection<ImageDetail> PartyImageDetails { get; set; } = new List<ImageDetail>();
    }
}
