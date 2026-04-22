using eQ.Gold.Vista.API.Data;
using eQ.Gold.Vista.API.Entities;
using eQ.Gold.Vista.API.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Drawing;

namespace eQ.Gold.Vista.API.Services
{
    public interface IInwardService
    {
        Task<InwardHeader> AddInwardAsync(InwardHeader newInwardHeader, string userId);
        Task<List<InwardHeader>> GetAllInwardAsync();
        Task<List<object>> GetAvailableInwardFullnoAsync();
        Task<List<object>> GetAvailableInwardDetailsFullnoAsync();
        Task<List<object>> GetAvailableInwardDetailsFullnoALLAsync();
        Task<IEnumerable<InwardHeader>> GetInwardByIdAsync(int iwhId);
        Task<salesHeader?> GetInwardByIdDetailsforsalesAsync(int iwhId);
        Task<salesHeader?> GetInwardByIdOnlyDetailsforsalesAsync(int detailId);
        Task<salesHeader?> GetInwardByIdOnlyDetailsforsalesALLSAsync();
        Task<InwardHeader> UpdateInwardAsync(int iwhId, InwardHeader updatedInwardHeader, string userId);
    }

    public class InwardService : IInwardService
    {
        private readonly IInwardRepository _inwardRepository;
        private readonly GoldVistaDbContext _db;

        public InwardService(IInwardRepository inwardService, GoldVistaDbContext db)
        {
            _inwardRepository = inwardService;
            _db = db;

        }

        public async Task<InwardHeader> AddInwardAsync(InwardHeader newInwardHeader, string userId)
        {
            if (newInwardHeader == null)
                throw new ArgumentNullException(nameof(newInwardHeader));

            await using var transaction = await _db.Database.BeginTransactionAsync();

            try
            {
                int createdBy = Convert.ToInt32(userId);
                int financeYearId = newInwardHeader.iwhFinanceYearId ?? 0;
                int branchId = newInwardHeader.IwhBranchId ?? 0;

                // Header running no
                int lastHeaderNo = await _db.InwardHeader
                    .Where(iw => iw.iwhFinanceYearId == financeYearId && iw.IwhBranchId == branchId)
                    .Select(iw => (int?)iw.IwhNo)
                    .MaxAsync() ?? 0;

                lastHeaderNo += 1;

                newInwardHeader.IwhNo = lastHeaderNo;
                newInwardHeader.iwhFullNo = "GVIW" + lastHeaderNo.ToString().PadLeft(6, '0');

                // Header audit fields
                newInwardHeader.iwhFinanceYearId = financeYearId;
                newInwardHeader.IwhCreatedDate = DateTime.Now;
                newInwardHeader.IwhCreatedBy = createdBy;
                newInwardHeader.IwhIsActive = true;

                // Common codes
                var financeCode = await _db.FinanceYear
                    .Where(fr => fr.FyId == financeYearId)
                    .Select(fr => fr.fyShortCode)
                    .FirstOrDefaultAsync();

                var branchCode = await _db.branches
                    .Where(br => br.BrnId == branchId)
                    .Select(br => br.BrnCode)
                    .FirstOrDefaultAsync();

                if (string.IsNullOrWhiteSpace(financeCode) || string.IsNullOrWhiteSpace(branchCode))
                    throw new Exception("Invalid finance year or branch.");

                // Detail audit fields + detail serial generation
                if (newInwardHeader.InwardDetails != null && newInwardHeader.InwardDetails.Any())
                {
                    var productIds = newInwardHeader.InwardDetails
                        .Select(x => x.IwdItemTypeId)
                        .Distinct()
                        .ToList();

                    // Load product codes once
                    var productCodeMap = await _db.Products
                        .Where(pr => productIds.Contains(pr.ProductId))
                        .Select(pr => new
                        {
                            pr.ProductId,
                            pr.ProductCode
                        })
                        .ToDictionaryAsync(x => x.ProductId, x => x.ProductCode);

                    // Get current max serial no from DB once per product
                    var dbMaxPerProduct = await _db.InwardDetail
                        .Where(x => x.iwdFinanceYearId == financeYearId && productIds.Contains(x.IwdItemTypeId))
                        .GroupBy(x => x.IwdItemTypeId)
                        .Select(g => new
                        {
                            ProductId = g.Key,
                            MaxNo = g.Max(x => (int?)x.iwdSerialDetailNo) ?? 0
                        })
                        .ToDictionaryAsync(x => x.ProductId, x => x.MaxNo);

                    // Running tracker for this save request
                    var runningNoPerProduct = new Dictionary<int, int>();

                    foreach (var detail in newInwardHeader.InwardDetails)
                    {
                        int productId = detail.IwdItemTypeId;

                        if (!productCodeMap.TryGetValue(productId, out var productCode) || string.IsNullOrWhiteSpace(productCode))
                            throw new Exception($"Invalid product code for product id {productId}.");

                        if (!runningNoPerProduct.ContainsKey(productId))
                        {
                            runningNoPerProduct[productId] = dbMaxPerProduct.TryGetValue(productId, out var currentMax)
                                ? currentMax
                                : 0;
                        }

                        runningNoPerProduct[productId] += 1;

                        int nextNo = runningNoPerProduct[productId];

                        detail.iwdFinanceYearId = financeYearId;
                        detail.IwdCreatedBy = createdBy;
                        detail.IwdCreatedDate = DateTime.Now;
                        detail.iwdSerialDetailNo = nextNo;
                        detail.IwdSerialNo = $"{branchCode}{financeCode}{productCode}{nextNo.ToString().PadLeft(6, '0')}";
                    }
                }

                await _db.InwardHeader.AddAsync(newInwardHeader);
                await _db.SaveChangesAsync();

                await transaction.CommitAsync();
                return newInwardHeader;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        public async Task<List<InwardHeader>> GetAllInwardAsync()
        {
            return await _db.InwardHeader
                .Include(x => x.InwardDetails)
                .OrderByDescending(x => x.IwhId)
                .ToListAsync();
        }
        public async Task<List<object>> GetAvailableInwardFullnoAsync()
        {
            return await _db.InwardHeader
                .Where(iw => !_db.salesHeader
                    .Any(sh => sh.sihInwardId == iw.IwhId))
                .Select(iw => new
                {
                    iw.IwhId,
                    iw.iwhFullNo
                })
                .Cast<object>()
                .ToListAsync();
        }

        public async Task<List<object>> GetAvailableInwardDetailsFullnoAsync()
        {
            return await _db.InwardDetail
                .Where(iw => !_db.salesDetail
                    .Any(sh => sh.sidInwardId == iw.IwdDetailId))
                .Select(iw => new
                {
                    iw.IwdDetailId,
                    iw.IwdSerialNo
                })
                .Cast<object>()
                .ToListAsync();
        }

        public async Task<List<object>> GetAvailableInwardDetailsFullnoALLAsync()
        {
            return await _db.InwardDetail
                .Select(iw => new
                {
                    iw.IwdDetailId,
                    iw.IwdSerialNo
                })
                .Cast<object>()
                .ToListAsync();
        }

        public async Task<IEnumerable<InwardHeader>> GetInwardByIdAsync(int iwhId)
        {
            var data = await _db.InwardHeader
                .Include(x => x.InwardDetails)
                .Where(x => x.IwhId == iwhId)
                .ToListAsync();

            return data;
        }

        public async Task<salesHeader?> GetInwardByIdDetailsforsalesAsync(int iwhId)
        {
            var inward = await _db.InwardHeader
                .Include(x => x.InwardDetails)
                .FirstOrDefaultAsync(x => x.IwhId == iwhId);

            if (inward == null)
                return null;

            var salesData = new salesHeader
            {
                // set sales number based on your logic
                // sihNo = inward.IwhNo,  // use only if required
                sihDate = inward.IwhDate,
                sihTagNo = inward.IwhTagNo,
                sihFullNo = inward.iwhFullNo,
                sihPartyId = inward.IwhPartyId,
                sihInwardId = (int)inward.IwhId, // better change salesHeader.sihInwardId to long
                sihReferenceNo = inward.IwhReferenceNo,
                sihBranchId = inward.IwhBranchId,
                sihFinanceYearId = inward.iwhFinanceYearId,
                sihRemarks = inward.IwhRemarks,
                sihStatus = inward.IwhStatus,
                sihIsActive = inward.IwhIsActive,
                sihCreatedBy = inward.IwhCreatedBy,
                sihCreatedDate = inward.IwhCreatedDate,
                sihModifiedBy = inward.IwhModifiedBy,
                sihModifiedDate = inward.IwhModifiedDate,

                // not available in inward, so keep null or assign separately
                sihBillingAddress = null,
                sihShippingAddress = null,
                sihGstNo = null,
                sihPanNo = null,
                sihPhoneNo = null,

                salesDetails = inward.InwardDetails?.Select(d => new salesDetail
                {
                    sidSerialNo = d.IwdSerialNo,
                    sidItemCategoryId = d.IwdItemCategoryId,
                    sidItemTypeId = d.IwdItemTypeId,
                    sidPurityId = d.IwdPurityId,
                    sidPurityPercent = d.IwdPurityPercent,
                    sidIsOldGold = d.IwdIsOldGold,
                    sidDescription = d.IwdDescription,
                    sidGramns = d.iwdGramns,
                    sidGramsValue = d.iwdGramsValue,
                    siWastagePercentage = d.siWastagePercentage,
                    sidWastageGrams = d.iwdWastageGrams,
                    sidMakingPercenatage = d.iwdMakingPercenatage,
                    sidMakingCharges = d.iwdMakingCharges,
                    sidGstPercentage = d.iwdGstPercentage,
                    sidGstValue = d.iwdGstValue,
                    sidNetAmount = d.iwdNetAmount,
                    sidGrossWeight = d.IwdGrossWeight,
                    sidStoneWeight = d.IwdStoneWeight,
                    sidDustWeight = d.IwdDustWeight,
                    sidLessWeight = d.IwdLessWeight,
                    sidNetWeight = d.IwdNetWeight,
                    sidPureWeight = d.IwdPureWeight,
                    sidQuantity = d.IwdQuantity,
                    sidUomId = d.IwdUomId,
                    sidRatePerGram = d.IwdRatePerGram,
                    sidItemValue = d.IwdItemValue,
                    sidImagePath = d.IwdImagePath,
                    sidFinanceYearId = d.iwdFinanceYearId,
                    sidCreatedBy = d.IwdCreatedBy,
                    sidCreatedDate = d.IwdCreatedDate,
                    sidModifiedBy = d.IwdModifiedBy,
                    sidModifiedDate = d.IwdModifiedDate
                }).ToList()
            };

            return salesData;
        }

        public async Task<salesHeader?> GetInwardByIdOnlyDetailsforsalesAsync(int detailId)
        {
            var d = await _db.InwardDetail
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.IwdDetailId == detailId);

            if (d == null)
                return null;

            var salesData = new salesHeader
            {
                sihBillingAddress = null,
                sihShippingAddress = null,
                sihGstNo = null,
                sihPanNo = null,
                sihPhoneNo = null,

                salesDetails = new List<salesDetail>
        {
            new salesDetail
            {
                sidDetailId = 0,
                sidHeaderId = 0,
                sidSerialNo = d.IwdSerialNo,
                sidItemCategoryId = d.IwdItemCategoryId,
                sidItemTypeId = d.IwdItemTypeId,
                sidPurityId = d.IwdPurityId,
                sidPurityPercent = d.IwdPurityPercent,
                sidIsOldGold = d.IwdIsOldGold,
                sidDescription = d.IwdDescription,
                sidGramns = d.iwdGramns,
                sidGramsValue = d.iwdGramsValue,
                siWastagePercentage = d.siWastagePercentage,
                sidWastageGrams = d.iwdWastageGrams,
                sidMakingPercenatage = d.iwdMakingPercenatage,
                sidMakingCharges = d.iwdMakingCharges,
                sidGstPercentage = d.iwdGstPercentage,
                sidGstValue = d.iwdGstValue,
                sidNetAmount = d.iwdNetAmount,
                sidGrossWeight = d.IwdGrossWeight,
                sidStoneWeight = d.IwdStoneWeight,
                sidDustWeight = d.IwdDustWeight,
                sidLessWeight = d.IwdLessWeight,
                sidNetWeight = d.IwdNetWeight,
                sidPureWeight = d.IwdPureWeight,
                sidQuantity = d.IwdQuantity,
                sidUomId = d.IwdUomId,
                sidRatePerGram = d.IwdRatePerGram,
                sidItemValue = d.IwdItemValue,
                sidImagePath = d.IwdImagePath,
                sidFinanceYearId = d.iwdFinanceYearId,
                sidCreatedBy = d.IwdCreatedBy,
                sidCreatedDate = d.IwdCreatedDate,
                sidModifiedBy = d.IwdModifiedBy,
                sidModifiedDate = d.IwdModifiedDate
            }
        }
            };

            return salesData;
        }

        public async Task<salesHeader?> GetInwardByIdOnlyDetailsforsalesALLSAsync()
        {
            var details = await _db.InwardDetail
                .AsNoTracking()
                .ToListAsync();

            if (details == null || !details.Any())
                return null;

            var salesData = new salesHeader
            {
                sihBillingAddress = null,
                sihShippingAddress = null,
                sihGstNo = null,
                sihPanNo = null,
                sihPhoneNo = null,

                salesDetails = details.Select(d => new salesDetail
                {
                    sidDetailId = 0,
                    sidHeaderId = 0,
                    sidSerialNo = d.IwdSerialNo,
                    sidItemCategoryId = d.IwdItemCategoryId,
                    sidItemTypeId = d.IwdItemTypeId,
                    sidPurityId = d.IwdPurityId,
                    sidPurityPercent = d.IwdPurityPercent,
                    sidIsOldGold = d.IwdIsOldGold,
                    sidDescription = d.IwdDescription,
                    sidGramns = d.iwdGramns,
                    sidGramsValue = d.iwdGramsValue,
                    siWastagePercentage = d.siWastagePercentage,
                    sidWastageGrams = d.iwdWastageGrams,
                    sidMakingPercenatage = d.iwdMakingPercenatage,
                    sidMakingCharges = d.iwdMakingCharges,
                    sidGstPercentage = d.iwdGstPercentage,
                    sidGstValue = d.iwdGstValue,
                    sidNetAmount = d.iwdNetAmount,
                    sidGrossWeight = d.IwdGrossWeight,
                    sidStoneWeight = d.IwdStoneWeight,
                    sidDustWeight = d.IwdDustWeight,
                    sidLessWeight = d.IwdLessWeight,
                    sidNetWeight = d.IwdNetWeight,
                    sidPureWeight = d.IwdPureWeight,
                    sidQuantity = d.IwdQuantity,
                    sidUomId = d.IwdUomId,
                    sidRatePerGram = d.IwdRatePerGram,
                    sidItemValue = d.IwdItemValue,
                    sidImagePath = d.IwdImagePath,
                    sidFinanceYearId = d.iwdFinanceYearId,
                    sidCreatedBy = d.IwdCreatedBy,
                    sidCreatedDate = d.IwdCreatedDate,
                    sidModifiedBy = d.IwdModifiedBy,
                    sidModifiedDate = d.IwdModifiedDate
                }).ToList()
            };

            return salesData;
        }
        public async Task<InwardHeader> UpdateInwardAsync(int iwhId, InwardHeader updatedInwardHeader, string userId)
        {
            using var transaction = await _db.Database.BeginTransactionAsync();

            try
            {
                var existing = await _db.InwardHeader
                    .Include(x => x.InwardDetails)
                    .FirstOrDefaultAsync(x => x.IwhId == iwhId);

                if (existing == null)
                    throw new Exception("Inward not found");

                int modifiedBy = Convert.ToInt32(userId);

                // ✅ Update Header
                existing.IwhDate = updatedInwardHeader.IwhDate;
                existing.IwhTagNo = updatedInwardHeader.IwhTagNo;
                existing.IwhPartyId = updatedInwardHeader.IwhPartyId;
                existing.IwhReferenceNo = updatedInwardHeader.IwhReferenceNo;
                existing.IwhRemarks = updatedInwardHeader.IwhRemarks;
                existing.IwhStatus = updatedInwardHeader.IwhStatus; // IMPORTANT
                existing.IwhModifiedBy = modifiedBy;
                existing.IwhModifiedDate = DateTime.Now;

                // ✅ Remove old details
                _db.InwardDetail.RemoveRange(existing.InwardDetails);

                // ✅ Add new details
                if (updatedInwardHeader.InwardDetails != null && updatedInwardHeader.InwardDetails.Any())
                {

                    foreach (var detail in updatedInwardHeader.InwardDetails)
                    {
                        detail.IwdHeaderId = existing.IwhId;
                        detail.IwdCreatedBy = modifiedBy;
                        detail.IwdCreatedDate = DateTime.Now;
                    }

                    existing.InwardDetails = updatedInwardHeader.InwardDetails;
                }
                else
                {
                    throw new Exception("Inward details cannot be empty");
                }

                // ✅ SAVE FIRST (to generate IwdDetailId)
                await _db.SaveChangesAsync();

                // =====================================================
                // ✅ STOCK CREATION ONLY ON APPROVE
                // =====================================================
                if (existing.IwhStatus == "Approved")
                {

                    // ✅ Get fresh details
                    var allDetails = await _db.InwardDetail
                        .Where(x => x.IwdHeaderId == iwhId)
                        .ToListAsync();

                    foreach (var detail in allDetails)
                    {
                        var stock = new Stock
                        {
                            StkProductId = detail.IwdItemTypeId,
                            StkUomId = detail.IwdUomId,
                            StkRefFinanceYearId = detail.iwdFinanceYearId,
                            StkOldQuantity = 0,
                            StkPurchaseQuantity = detail.IwdNetWeight, // ✅ PURCHASE
                            StkSalesQuantity = 0,
                            StkPurchaseReturnQuantity = 0,
                            StkSalesReturnQuantity = 0,
                            StkCorrectionQuantity = 0,
                            StkRefNo = detail.IwdDetailId,
                            StkTransactionType = "Inward",
                            StkPartyId = existing.IwhPartyId > int.MaxValue
                                ? null
                                : (int?)existing.IwhPartyId,
                            StkProductRate = detail.IwdRatePerGram,
                            StkBranchId = existing.IwhBranchId ?? 0,
                            StkCreatedBy = modifiedBy,
                            StkCreatedDate = DateTime.Now
                        };

                        await _db.Stock.AddAsync(stock);
                    }

                    await _db.SaveChangesAsync();
                }

                await transaction.CommitAsync();

                return existing;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
