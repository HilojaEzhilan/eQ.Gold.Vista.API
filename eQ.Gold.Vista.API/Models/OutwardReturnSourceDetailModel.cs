namespace eQ.Gold.Vista.API.Models
{
    public class OutwardReturnSourceDetailModel
    {
        public long OutwardDetailId { get; set; }
        public long InwardDetailId { get; set; }
        public string SourceTagNo { get; set; }
        public string SourceSerialNo { get; set; } = string.Empty;
        public int ItemCategoryId { get; set; }
        public int ItemTypeId { get; set; }
        public int PurityId { get; set; }
        public decimal? PurityPercent { get; set; }
        public decimal NetWeight { get; set; }
        public decimal? PureWeight { get; set; }
        public int Quantity { get; set; }
        public decimal ReturnedNetWeight { get; set; }
        public decimal BalanceNetWeight { get; set; }
    }
}
