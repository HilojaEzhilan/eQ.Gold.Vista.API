using System.Collections.Generic;

namespace eQ.Gold.Vista.API.Models
{
    // For dropdown binding: select inward detail by serial no
    public class AvailableInwardDetailModel
    {
        public long IwdDetailId { get; set; }
        public long IwhId { get; set; }

        public string InwardNo { get; set; } = string.Empty;
        public string TagNo { get; set; } = string.Empty;
        public string SerialNo { get; set; } = string.Empty;

        public int ItemCategoryId { get; set; }
        public int ItemTypeId { get; set; }

        public decimal NetWeight { get; set; }
        public decimal? PureWeight { get; set; }
        public int Quantity { get; set; }
    }

    public class InwardDetailForOutwardModel
    {
        public long IwdDetailId { get; set; }
        public long IwhId { get; set; }
        public string InwardNo { get; set; } = string.Empty;
        public string? TagNo { get; set; }
        public string? SerialNo { get; set; }
        public int ItemCategoryId { get; set; }
        public int ItemTypeId { get; set; }
        public int PurityId { get; set; }
        public decimal? PurityPercent { get; set; }
        public decimal? GrossWeight { get; set; }
        public decimal? StoneWeight { get; set; }
        public decimal? DustWeight { get; set; }
        public decimal? LessWeight { get; set; }
        public decimal NetWeight { get; set; }
        public decimal? PureWeight { get; set; }
        public int Quantity { get; set; }
        public int? UomId { get; set; }
        public decimal? Grams { get; set; }
        public decimal? GramsValue { get; set; }
        public decimal? WastagePercentage { get; set; }
        public decimal? WastageGrams { get; set; }
        public decimal? MakingPercentage { get; set; }
        public decimal? MakingPercentageGram { get; set; }
        public decimal? MakingCharges { get; set; }
        public decimal? GrossAmount { get; set; }
        public decimal? GstPercentage { get; set; }
        public decimal? GstValue { get; set; }
        public decimal? NetAmount { get; set; }
        public decimal? RatePerGram { get; set; }
        public decimal? ItemValue { get; set; }
        public string? Description { get; set; }
        public int IsOldGold { get; set; }
    }

    public class InwardDetailForOutwardRequest
    {
        public List<long> InwardIds { get; set; } = new List<long>();
    }

    public class SerialLookupModel
    {
        public long IwdDetailId { get; set; }
        public string SerialNo { get; set; } = string.Empty;
    }

    // Return source row model
  

 
}