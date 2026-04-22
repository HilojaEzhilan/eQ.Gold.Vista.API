using System;
using System.Collections.Generic;

namespace eQ.Gold.Vista.API.Entities
{
    public sealed class SalesReportDto
    {
        public long SalesId { get; set; }
        public int SalesNo { get; set; }
        public string? SalesFullNo { get; set; }
        public DateTime SalesDate { get; set; }
        public string? HeaderTagNo { get; set; }
        public long PartyId { get; set; }
        public string? PartyName { get; set; }
        public int InwardId { get; set; }
        public string? ReferenceNo { get; set; }
        public int? BranchId { get; set; }
        public int? FinanceYearId { get; set; }
        public string? Remarks { get; set; }
        public string? BillingAddress { get; set; }
        public string? ShippingAddress { get; set; }
        public string? GstNo { get; set; }
        public string? PanNo { get; set; }
        public string? PhoneNo { get; set; }
        public string Status { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public List<SalesReportDetailDto> Details { get; set; } = new();
    }

    public sealed class SalesReportDetailDto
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
