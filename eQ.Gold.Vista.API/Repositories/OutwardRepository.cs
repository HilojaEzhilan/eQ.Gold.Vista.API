using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using eQ.Gold.Vista.API.Data;
using eQ.Gold.Vista.API.Entities;
using eQ.Gold.Vista.API.Models;

namespace eQ.Gold.Vista.API.Repositories
{
    public interface IOutwardRepository : IRepository<OutwardHeader>
    {
        Task<OutwardHeader?> GetByIdLongAsync(long id);
        Task<OutwardHeader?> GetByIdWithDetailsAsync(long id);
        Task<string> GenerateOutwardNoAsync(int financeYearId, int branchId, int itemTypeId, string transactionType);
        Task<string> GenerateTagNoAsync(int financeYearId, int branchId, int itemTypeId, string transactionType);

        Task<List<AvailableInwardDetailModel>> GetAvailableInwardDetailsAsync();
        Task<InwardDetailForOutwardModel?> GetInwardDetailByIdAsync(long iwdDetailId);

        Task<OutwardReturnSourceModel?> GetOutwardReturnSourceAsync(long outwardId);
    }

    public class OutwardRepository : BaseRepository<OutwardHeader>, IOutwardRepository
    {
        public OutwardRepository(GoldVistaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<OutwardHeader?> GetByIdLongAsync(long id)
        {
            return await _db.Set<OutwardHeader>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.owh_id == id);
        }

        public async Task<OutwardHeader?> GetByIdWithDetailsAsync(long id)
        {
            return await _db.Set<OutwardHeader>()
                .Include(x => x.outward_detail)
                .FirstOrDefaultAsync(x => x.owh_id == id);
        }

        public async Task<string> GenerateOutwardNoAsync(int financeYearId, int branchId, int itemTypeId, string transactionType)
        {
            var prefix = transactionType == "GoldsmithReturn" ? "GVRT" : "GVOW";

            var lastCode = await _db.Set<OutwardHeader>()
                .Where(x => x.owh_finance_year_id == financeYearId
                         && x.owh_branch_id == branchId
                         && x.owh_transaction_type == transactionType)
                .OrderByDescending(x => x.owh_id)
                .Select(x => x.owh_FullNo)
                .FirstOrDefaultAsync();

            var nextNumber = 1;

            if (!string.IsNullOrWhiteSpace(lastCode))
            {
                var digits = new string(lastCode.Where(char.IsDigit).ToArray());
                if (int.TryParse(digits, out var parsed))
                {
                    nextNumber = parsed + 1;
                }
            }

            return $"{prefix}{nextNumber.ToString().PadLeft(6, '0')}";
        }

        public async Task<string> GenerateTagNoAsync(int financeYearId, int branchId, int itemTypeId, string transactionType)
        {
            var prefix = transactionType == "GoldsmithReturn" ? "GRT" : "GOT";

            var count = await _db.Set<OutwardDetail>()
                .CountAsync(x => x.owd_finance_year_id == financeYearId
                              && x.owd_branch_id == branchId
                              && x.owd_item_type_id == itemTypeId);

            return $"{prefix}-{itemTypeId}-{(count + 1).ToString().PadLeft(4, '0')}";
        }

        public override int GetLastedRecordNumber()
        {
            return _db.Set<OutwardHeader>()
                .Select(x => (int)x.owh_id)
                .DefaultIfEmpty()
                .Max();
        }

        public async Task<List<AvailableInwardDetailModel>> GetAvailableInwardDetailsAsync()
        {
            return await (
                from h in _db.Set<InwardHeader>()
                join d in _db.Set<InwardDetail>() on h.IwhId equals d.IwdHeaderId
                where h.IwhIsActive
                orderby h.IwhId descending, d.IwdDetailId descending
                select new AvailableInwardDetailModel
                {
                    IwdDetailId = d.IwdDetailId,
                    IwhId = h.IwhId,
                    InwardNo = !string.IsNullOrWhiteSpace(h.iwhFullNo) ? h.iwhFullNo : h.IwhNo.ToString(),
                    TagNo = h.IwhTagNo ?? string.Empty,
                    SerialNo = d.IwdSerialNo ?? string.Empty,
                    ItemCategoryId = d.IwdItemCategoryId,
                    ItemTypeId = d.IwdItemTypeId,
                    NetWeight = d.IwdNetWeight,
                    PureWeight = d.IwdPureWeight,
                    Quantity = d.IwdQuantity
                }
            ).ToListAsync();
        }

        public async Task<InwardDetailForOutwardModel?> GetInwardDetailByIdAsync(long iwdDetailId)
        {
            return await (
                from h in _db.Set<InwardHeader>()
                join d in _db.Set<InwardDetail>() on h.IwhId equals d.IwdHeaderId
                where d.IwdDetailId == iwdDetailId && h.IwhIsActive
                select new InwardDetailForOutwardModel
                {
                    IwdDetailId = d.IwdDetailId,
                    IwhId = h.IwhId,
                    InwardNo = !string.IsNullOrWhiteSpace(h.iwhFullNo) ? h.iwhFullNo : h.IwhNo.ToString(),
                    TagNo = h.IwhTagNo ?? string.Empty,
                    SerialNo = d.IwdSerialNo ?? string.Empty,

                    ItemCategoryId = d.IwdItemCategoryId,
                    ItemTypeId = d.IwdItemTypeId,

                    PurityId = d.IwdPurityId,
                    PurityPercent = d.IwdPurityPercent,

                    IsOldGold = d.IwdIsOldGold,

                    Quantity = d.IwdQuantity,
                    UomId = d.IwdUomId,

                    Description = d.IwdDescription ?? string.Empty,

                    Grams = d.iwdGramns,
                    GramsValue = d.iwdGramsValue,
                    WastagePercentage = d.siWastagePercentage,
                    WastageGrams = d.iwdWastageGrams,
                    MakingPercentage = d.iwdMakingPercenatage,
                    MakingPercentageGram = d.iwdmakingpergram,
                    MakingCharges = d.iwdMakingCharges,
                    GrossAmount = d.iwdgrossamount,
                    GstPercentage = d.iwdGstPercentage,
                    GstValue = d.iwdGstValue,
                    NetAmount = d.iwdNetAmount,

                    GrossWeight = d.IwdGrossWeight,
                    StoneWeight = d.IwdStoneWeight,
                    DustWeight = d.IwdDustWeight,
                    LessWeight = d.IwdLessWeight,
                    NetWeight = d.IwdNetWeight,
                    PureWeight = d.IwdPureWeight,

                    RatePerGram = d.IwdRatePerGram,
                    ItemValue = d.IwdItemValue
                }
            ).FirstOrDefaultAsync();
        }

        public async Task<OutwardReturnSourceModel?> GetOutwardReturnSourceAsync(long outwardId)
        {
            var header = await _db.Set<OutwardHeader>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.owh_id == outwardId && x.owh_transaction_type == "GoldsmithOutward");

            if (header == null)
            {
                return null;
            }

            var returnedLookup = await (
                from h in _db.Set<OutwardHeader>()
                join d in _db.Set<OutwardDetail>() on h.owh_id equals d.owd_header_id
                where h.owh_transaction_type == "GoldsmithReturn"
                   && h.owh_reference_no == outwardId.ToString()
                group d by d.owd_inward_detail_id into g
                select new
                {
                    InwardDetailId = g.Key,
                    ReturnedWeight = g.Sum(x => x.owd_net_weight)
                }
            ).ToDictionaryAsync(x => x.InwardDetailId, x => x.ReturnedWeight);

            var details = await _db.Set<OutwardDetail>()
                .Where(x => x.owd_header_id == outwardId)
                .OrderBy(x => x.owd_detail_id)
                .Select(x => new OutwardReturnSourceDetailModel
                {
                    OutwardDetailId = x.owd_detail_id,
                    InwardDetailId = x.owd_inward_detail_id,
                    SourceSerialNo = x.owd_serial_no ?? string.Empty,
                    SourceTagNo = x.owd_tag_no ?? string.Empty,
                    ItemCategoryId = x.owd_item_category_id,
                    ItemTypeId = x.owd_item_type_id,
                    PurityId = x.owd_purity_id,
                    PurityPercent = x.owd_purity_percent,
                    NetWeight = x.owd_net_weight,
                    PureWeight = x.owd_pure_weight,
                    Quantity = x.owd_quantity,
                    ReturnedNetWeight = 0,
                    BalanceNetWeight = x.owd_net_weight
                })
                .ToListAsync();

            foreach (var item in details)
            {
                decimal alreadyReturned = 0;

                if (returnedLookup.ContainsKey(item.InwardDetailId))
                {
                    alreadyReturned = returnedLookup[item.InwardDetailId];
                }

                item.ReturnedNetWeight = alreadyReturned;
                item.BalanceNetWeight = item.NetWeight - alreadyReturned;
            }

            return new OutwardReturnSourceModel
            {
                OutwardId = header.owh_id,
                OutwardNo = header.owh_FullNo,
                OutwardDate = header.owh_date,
                PartyId = header.owh_party_id,
                BranchId = header.owh_branch_id,
                FinanceYearId = header.owh_finance_year_id,
                TagNo = header.owh_tag_no ?? string.Empty,
                Details = details
            };
        }
    }
}