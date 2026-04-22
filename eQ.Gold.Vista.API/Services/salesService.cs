using eQ.Gold.Vista.API.Data;
using eQ.Gold.Vista.API.Entities;
using eQ.Gold.Vista.API.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Drawing;

namespace eQ.Gold.Vista.API.Services
{
    public interface ISalesService
    {
        Task<salesHeader> AddsalesAsync(salesHeader newsalesHeader, string userId);
        Task<List<salesHeader>> GetAllsalesAsync();
        Task<IEnumerable<salesHeader>> GetsalesByIdAsync(int sihId);
        Task<salesHeader> UpdatesalesAsync(int sihId, salesHeader updatedsalesHeader, string userId);
    }

    public class salesService : ISalesService
    {
        private readonly ISalesRepository _salesRepository;
        private readonly GoldVistaDbContext _db;

        public salesService(ISalesRepository salesService, GoldVistaDbContext db)
        {
            _salesRepository = salesService;
            _db = db;

        }

        public async Task<salesHeader> AddsalesAsync(salesHeader newsalesHeader, string userId)
        {
            if (newsalesHeader == null)
                throw new ArgumentNullException(nameof(newsalesHeader));

            using var transaction = await _db.Database.BeginTransactionAsync();

            try
            {
                int createdBy = Convert.ToInt32(userId);
                var finaceYearid = newsalesHeader.sihFinanceYearId ?? 0;
                // Generate next sales number
                int lastNo = Convert.ToInt32(_db.salesHeader.Where(iw => iw.sihFinanceYearId == finaceYearid && iw.sihBranchId == newsalesHeader.sihBranchId).Select(fr => fr.sihNo).DefaultIfEmpty().Max());
                lastNo = lastNo + 1;
                newsalesHeader.sihFullNo = "GVSLS" + (lastNo.ToString().PadLeft(6, '0'));
                 

                newsalesHeader.sihNo = lastNo;

                // Header audit fields
                newsalesHeader.sihFinanceYearId = finaceYearid;
                newsalesHeader.sihCreatedDate = DateTime.Now;
                newsalesHeader.sihCreatedBy = createdBy;
                newsalesHeader.sihIsActive = true;

                // Detail audit fields
                if (newsalesHeader.salesDetails != null && newsalesHeader.salesDetails.Any())
                {

                    foreach (var detail in newsalesHeader.salesDetails)
                    {
                        detail.sidCreatedBy = createdBy;
                        detail.sidCreatedDate = DateTime.UtcNow;
                        detail.sidFinanceYearId = finaceYearid;
                    }
                }

                // Save header + details first
                await _db.salesHeader.AddAsync(newsalesHeader);
                await _db.SaveChangesAsync();

                // Add stock entries after detail ids are generated
                //if (newsalesHeader.salesDetails != null && newsalesHeader.salesDetails.Any())
                //{
                //    foreach (var detail in newsalesHeader.salesDetails)
                //    {
                //        var stock = new Stock
                //        {
                //            StkProductId = detail.sidItemTypeId,
                //            StkUomId = detail.sidUomId,
                //            StkRefFinanceYearId = detail.sidFinanceYearId,
                //            StkOldQuantity = 0,
                //            StkPurchaseQuantity = 0,
                //            StkSalesQuantity = detail.sidNetWeight,
                //            StkPurchaseReturnQuantity = 0,
                //            StkSalesReturnQuantity = 0,
                //            StkCorrectionQuantity = 0,
                //            StkRefNo = detail.sidDetailId,
                //            StkTransactionType = "sales",
                //            StkPartyId = newsalesHeader.sihPartyId > int.MaxValue
                //                ? null
                //                : (int?)newsalesHeader.sihPartyId,
                //            StkProductRate = detail.sidRatePerGram,
                //            StkBranchId = newsalesHeader.sihBranchId ?? 0,
                //            StkCreatedBy = createdBy,
                //            StkCreatedDate = DateTime.Now,
                //            StkModifiedBy = null,
                //            StkModifiedDate = null
                //        };

                //        await _db.Stock.AddAsync(stock);
                //    }

                //    await _db.SaveChangesAsync();
                //}

                await transaction.CommitAsync();
                return newsalesHeader;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        public async Task<List<salesHeader>> GetAllsalesAsync()
        {
            return await _db.salesHeader
                .Include(x => x.salesDetails)
                .OrderByDescending(x => x.sihId)
                .ToListAsync();
        }

        public async Task<IEnumerable<salesHeader>> GetsalesByIdAsync(int sihId)
        {
            var data = await _db.salesHeader
                .Include(x => x.salesDetails)
                .Where(x => x.sihId == sihId)
                .ToListAsync();

            return data;
        }

        public async Task<salesHeader> UpdatesalesAsync(int sihId, salesHeader updatedsalesHeader, string userId)
        {
            using var transaction = await _db.Database.BeginTransactionAsync();

            try
            {
                var existing = await _db.salesHeader
                    .Include(x => x.salesDetails)
                    .FirstOrDefaultAsync(x => x.sihId == sihId);

                if (existing == null)
                    throw new Exception("Sales not found");

                int modifiedBy = Convert.ToInt32(userId);

                // ✅ Update Header
                existing.sihDate = updatedsalesHeader.sihDate;
                existing.sihTagNo = updatedsalesHeader.sihTagNo;
                existing.sihPartyId = updatedsalesHeader.sihPartyId;
                existing.sihReferenceNo = updatedsalesHeader.sihReferenceNo;
                existing.sihRemarks = updatedsalesHeader.sihRemarks;
                existing.sihStatus = updatedsalesHeader.sihStatus; // ✅ FIXED
                existing.sihModifiedBy = modifiedBy;
                existing.sihModifiedDate = DateTime.Now;

                // ✅ Remove old details
                _db.salesDetail.RemoveRange(existing.salesDetails);

                // ✅ Add new details
                if (updatedsalesHeader.salesDetails != null && updatedsalesHeader.salesDetails.Any())
                {

                    foreach (var detail in updatedsalesHeader.salesDetails)
                    {
                        detail.sidHeaderId = existing.sihId;
                        detail.sidCreatedBy = modifiedBy;
                        detail.sidCreatedDate = DateTime.Now;
                    }

                    existing.salesDetails = updatedsalesHeader.salesDetails;
                }
                else
                {
                    throw new Exception("Sales details cannot be empty");
                }

                await _db.SaveChangesAsync();

                if (existing.sihStatus == "Approved")
                {
                    // ❗ Prevent duplicate stock entries
                    var existingStock = await _db.Stock
                        .Where(x => x.StkTransactionType == "sales"
                                 && _db.salesDetail.Any(d => d.sidDetailId == x.StkRefNo && d.sidHeaderId == sihId))
                        .ToListAsync();

                    _db.Stock.RemoveRange(existingStock);

                    // ✅ Get fresh details
                    var allDetails = await _db.salesDetail
                        .Where(x => x.sidHeaderId == sihId)
                        .ToListAsync();

                    foreach (var detail in allDetails)
                    {
                        var stock = new Stock
                        {
                            StkProductId = detail.sidItemTypeId,
                            StkUomId = detail.sidUomId,
                            StkRefFinanceYearId = detail.sidFinanceYearId,
                            StkOldQuantity = 0,
                            StkSalesQuantity = detail.sidNetWeight,
                            StkPurchaseReturnQuantity = 0,
                            StkSalesReturnQuantity = 0,
                            StkCorrectionQuantity = 0,
                            StkRefNo = detail.sidDetailId,
                            StkTransactionType = "sales",
                            StkPartyId = existing.sihPartyId > int.MaxValue
                                ? null
                                : (int?)existing.sihPartyId,
                            StkProductRate = detail.sidRatePerGram,
                            StkBranchId = existing.sihBranchId ?? 0,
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
