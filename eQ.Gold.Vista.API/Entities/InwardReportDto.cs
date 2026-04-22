using System;
using System.Collections.Generic;

namespace eQ.Gold.Vista.API.Entities
{
    public sealed class InwardReportDto
    {
        public long InwardId { get; set; }
        public int InwardNo { get; set; }
        public string? InwardFullNo { get; set; }
        public DateTime InwardDate { get; set; }
        public string? HeaderTagNo { get; set; }
        public long PartyId { get; set; }
        public string? PartyName { get; set; }
        public PartyReportInfoDto? PartyDetails { get; set; }
        public string? ReferenceNo { get; set; }
        public int? BranchId { get; set; }
        public BranchReportInfoDto? BranchDetails { get; set; }
        public int? FinanceYearId { get; set; }
        public string? Remarks { get; set; }
        public string Status { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public List<InwardReportDetailDto> Details { get; set; } = new();
    }

    public sealed class BranchReportInfoDto
    {
        public int? BranchId { get; set; }
        public string? BranchName { get; set; }
        public string? BranchCode { get; set; }
        public string? StallName { get; set; }
        public string? ContactNo { get; set; }
        public string? GstNo { get; set; }
        public string? PanNo { get; set; }
        public bool? IsDefault { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsGstBill { get; set; }
    }

    public sealed class PartyReportInfoDto
    {
        public int? PartyId { get; set; }
        public string? PartyCode { get; set; }
        public string? PartyName { get; set; }
        public string? Mobile { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? GstNo { get; set; }
        public string? Pan { get; set; }
        public string? Tin { get; set; }
        public string? Cst { get; set; }
        public string? Address1 { get; set; }
        public string? Address2 { get; set; }
        public string? Address3 { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? ZipCode { get; set; }
        public string? ContactPerson { get; set; }
        public string? ContactPersonPhoneNo { get; set; }
    }

    public sealed class InwardReportDetailDto
    {
        public long DetailId { get; set; }
        public string? TagNo { get; set; }
        public int ItemCategoryId { get; set; }
        public int ProductId { get; set; }
        public string? ProductCode { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int? ProductGroupId { get; set; }
        public string? ProductGroupName { get; set; }
        public int PurityId { get; set; }
        public decimal? PurityPercent { get; set; }
        public int IsOldGold { get; set; }
        public string? Description { get; set; }
        public decimal? Grams { get; set; }
        public decimal? GramsValue { get; set; }
        public decimal? WastagePercentage { get; set; }
        public decimal? WastageGrams { get; set; }
        public decimal? MakingPercentage { get; set; }
        public decimal? MakingCharges { get; set; }
        public decimal? GstPercentage { get; set; }
        public decimal? GstValue { get; set; }
        public decimal? NetAmount { get; set; }
        public decimal? GrossWeight { get; set; }
        public decimal? StoneWeight { get; set; }
        public decimal? DustWeight { get; set; }
        public decimal? LessWeight { get; set; }
        public decimal NetWeight { get; set; }
        public decimal? PureWeight { get; set; }
        public int Quantity { get; set; }
        public int? UomId { get; set; }
        public decimal? RatePerGram { get; set; }
        public decimal? ItemValue { get; set; }
        public string? ImagePath { get; set; }
        public int? DetailFinanceYearId { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
