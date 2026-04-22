namespace eQ.Gold.Vista.API.Models
{
    using System;
    using System.Collections.Generic;

    public class OutwardReturnSourceModel
    {
        public long OutwardId { get; set; }
        public string OutwardNo { get; set; } = string.Empty;
        public DateTime OutwardDate { get; set; } 
        public string TagNo { get; set; } = string.Empty;
        public long PartyId { get; set; }
        public int BranchId { get; set; }
        public int FinanceYearId { get; set; }

        public List<OutwardReturnSourceDetailModel> Details { get; set; } = new();
    }

}
