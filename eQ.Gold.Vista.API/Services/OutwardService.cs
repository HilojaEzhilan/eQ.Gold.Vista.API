using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using eQ.Gold.Vista.API.Data;
using eQ.Gold.Vista.API.Entities;
using eQ.Gold.Vista.API.Models;
using eQ.Gold.Vista.API.Repositories;

namespace eQ.Gold.Vista.API.Services
{
    public interface IOutwardService
    {
        Task<OutwardHeader> AddOutwardAsync(OutwardHeader model, int userId);
        Task<OutwardHeader> AddGoldsmithReturnAsync(long outwardId, OutwardHeader model, int userId);
        Task<List<OutwardHeader>> GetAllOutwardAsync();
        Task<OutwardHeader?> GetOutwardByIdAsync(long id);
        Task<OutwardReturnSourceModel?> GetOutwardReturnSourceAsync(long outwardId);
        Task<OutwardHeader> UpdateOutwardAsync(long id, OutwardHeader model, int userId);
        Task<string> GenerateOutwardNoAsync(int financeYearId, int branchId, int itemTypeId);
        Task<string> GenerateReturnNoAsync(int financeYearId, int branchId, int itemTypeId);
        Task<string> GenerateReturnTagNoAsync(int financeYearId, int branchId, int itemTypeId);

        Task<List<AvailableInwardDetailModel>> GetAvailableInwardDetailsAsync();
        Task<InwardDetailForOutwardModel?> GetInwardDetailByIdAsync(long iwdDetailId);
    }

    public class OutwardService : IOutwardService
    {
        private readonly IOutwardRepository _outwardRepository;
        private readonly GoldVistaDbContext _db;

        public OutwardService(IOutwardRepository outwardRepository, GoldVistaDbContext db)
        {
            _outwardRepository = outwardRepository;
            _db = db;
        }

        public async Task<OutwardHeader> AddOutwardAsync(OutwardHeader model, int userId)
        {
            model.owh_transaction_type = string.IsNullOrWhiteSpace(model.owh_transaction_type)
                ? "GoldsmithOutward"
                : model.owh_transaction_type;

            ValidateHeader(model, false);

            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                model.owh_FullNo = string.IsNullOrWhiteSpace(model.owh_FullNo)
                    ? await _outwardRepository.GenerateOutwardNoAsync(
                        model.owh_finance_year_id,
                        model.owh_branch_id,
                        GetHeaderItemTypeId(model),
                        "GoldsmithOutward")
                    : model.owh_FullNo;

                var maxNo = await _db.OutwardHeader
                    .OrderByDescending(x => x.owh_id)
                    .Select(x => x.owh_no)
                    .FirstOrDefaultAsync();

                model.owh_no = maxNo + 1;
                model.owh_created_by = userId;
                model.owh_created_date = DateTime.Now;
                model.owh_modified_by = null;
                model.owh_modified_date = null;
                model.owh_is_active = true;
                model.owh_status = string.IsNullOrWhiteSpace(model.owh_status) ? "Draft" : model.owh_status;

                var details = CleanDetails(model.outward_detail, model);
                PrepareNewDetails(details, model, userId);
                model.outward_detail = details;

                await _db.OutwardHeader.AddAsync(model);
                await _db.SaveChangesAsync();

                await ReplaceStockEntriesAsync(model, userId);

                await transaction.CommitAsync();
                return model;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<OutwardHeader> AddGoldsmithReturnAsync(long outwardId, OutwardHeader model, int userId)
        {
            model.owh_transaction_type = "GoldsmithReturn";
            model.owh_reference_no = outwardId.ToString();

            var source = await _outwardRepository.GetByIdWithDetailsAsync(outwardId);
            if (source == null)
            {
                throw new ArgumentException($"Outward entry with id {outwardId} not found.");
            }

            model.owh_party_id = model.owh_party_id > 0 ? model.owh_party_id : source.owh_party_id;
            model.owh_branch_id = model.owh_branch_id > 0 ? model.owh_branch_id : source.owh_branch_id;
            model.owh_finance_year_id = model.owh_finance_year_id > 0 ? model.owh_finance_year_id : source.owh_finance_year_id;
            model.owh_inward_no = model.owh_inward_no > 0 ? model.owh_inward_no : source.owh_inward_no;
            model.owh_tag_no = string.IsNullOrWhiteSpace(model.owh_tag_no) ? source.owh_tag_no : model.owh_tag_no;

            ValidateHeader(model, true);

            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                ValidateReturnQuantities(outwardId, model);

                model.owh_FullNo = string.IsNullOrWhiteSpace(model.owh_FullNo)
                    ? await _outwardRepository.GenerateOutwardNoAsync(
                        model.owh_finance_year_id,
                        model.owh_branch_id,
                        GetHeaderItemTypeId(model),
                        "GoldsmithReturn")
                    : model.owh_FullNo;

                var maxNo = await _db.OutwardHeader
                    .OrderByDescending(x => x.owh_id)
                    .Select(x => x.owh_no)
                    .FirstOrDefaultAsync();

                model.owh_no = maxNo + 1;
                model.owh_created_by = userId;
                model.owh_created_date = DateTime.Now;
                model.owh_modified_by = null;
                model.owh_modified_date = null;
                model.owh_is_active = true;
                model.owh_status = string.IsNullOrWhiteSpace(model.owh_status) ? "Draft" : model.owh_status;

                var details = CleanDetails(model.outward_detail, model);
                PrepareNewDetails(details, model, userId);
                model.outward_detail = details;

                await _db.OutwardHeader.AddAsync(model);
                await _db.SaveChangesAsync();

                await ReplaceStockEntriesAsync(model, userId);

                await transaction.CommitAsync();
                return model;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<List<OutwardHeader>> GetAllOutwardAsync()
        {
            return await _db.OutwardHeader
                .Include(x => x.outward_detail)
                .AsNoTracking()
                .OrderByDescending(x => x.owh_id)
                .ToListAsync();
        }

        public Task<OutwardHeader?> GetOutwardByIdAsync(long id)
        {
            return _outwardRepository.GetByIdWithDetailsAsync(id);
        }

        public Task<OutwardReturnSourceModel?> GetOutwardReturnSourceAsync(long outwardId)
        {
            return _outwardRepository.GetOutwardReturnSourceAsync(outwardId);
        }

        public async Task<OutwardHeader> UpdateOutwardAsync(long id, OutwardHeader model, int userId)
        {
            var isReturn = string.Equals(model.owh_transaction_type, "GoldsmithReturn", StringComparison.OrdinalIgnoreCase);

            model.owh_transaction_type = isReturn
                ? "GoldsmithReturn"
                : (string.IsNullOrWhiteSpace(model.owh_transaction_type) ? "GoldsmithOutward" : model.owh_transaction_type);

            ValidateHeader(model, isReturn);

            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                var existing = await _outwardRepository.GetByIdWithDetailsAsync(id);
                if (existing == null)
                {
                    throw new ArgumentException($"Outward entry with id {id} not found.");
                }

                existing.owh_no = model.owh_no > 0 ? model.owh_no : existing.owh_no;
                existing.owh_FullNo = string.IsNullOrWhiteSpace(model.owh_FullNo) ? existing.owh_FullNo : model.owh_FullNo;
                existing.owh_date = model.owh_date;
                existing.owh_tag_no = model.owh_tag_no;
                existing.owh_party_id = model.owh_party_id;
                existing.owh_transaction_type = model.owh_transaction_type;
                existing.owh_inward_no = model.owh_inward_no;
                existing.owh_reference_no = model.owh_reference_no;
                existing.owh_remarks = model.owh_remarks;
                existing.owh_status = string.IsNullOrWhiteSpace(model.owh_status) ? existing.owh_status : model.owh_status;
                existing.owh_is_active = model.owh_is_active;
                existing.owh_finance_year_id = model.owh_finance_year_id;
                existing.owh_branch_id = model.owh_branch_id;
                existing.owh_modified_by = userId;
                existing.owh_modified_date = DateTime.Now;

                var incomingDetails = CleanDetails(model.outward_detail, existing);
                var incomingIds = incomingDetails
                    .Where(x => x.owd_detail_id > 0)
                    .Select(x => x.owd_detail_id)
                    .ToHashSet();

                var existingDetails = existing.outward_detail.ToList();
                var toDelete = existingDetails
                    .Where(x => !incomingIds.Contains(x.owd_detail_id))
                    .ToList();

                if (toDelete.Count > 0)
                {
                    _db.OutwardDetail.RemoveRange(toDelete);
                }

                var serialNo = 1;
                foreach (var item in incomingDetails)
                {
                    if (item.owd_detail_id <= 0)
                    {
                        var newDetail = CreateDetail(item, existing, userId, serialNo++);
                        existing.outward_detail.Add(newDetail);
                        continue;
                    }

                    var existingDetail = existing.outward_detail.FirstOrDefault(x => x.owd_detail_id == item.owd_detail_id);
                    if (existingDetail == null)
                    {
                        var newDetail = CreateDetail(item, existing, userId, serialNo++);
                        existing.outward_detail.Add(newDetail);
                        continue;
                    }

                    MapDetail(existingDetail, item, existing, serialNo++);
                    existingDetail.owd_modified_by = userId;
                    existingDetail.owd_modified_date = DateTime.Now;
                }

                await _db.SaveChangesAsync();
                await ReplaceStockEntriesAsync(existing, userId);

                await transaction.CommitAsync();
                return existing;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public Task<string> GenerateOutwardNoAsync(int financeYearId, int branchId, int itemTypeId)
        {
            return _outwardRepository.GenerateOutwardNoAsync(financeYearId, branchId, itemTypeId, "GoldsmithOutward");
        }

        public Task<string> GenerateReturnNoAsync(int financeYearId, int branchId, int itemTypeId)
        {
            return _outwardRepository.GenerateOutwardNoAsync(financeYearId, branchId, itemTypeId, "GoldsmithReturn");
        }

        public Task<string> GenerateReturnTagNoAsync(int financeYearId, int branchId, int itemTypeId)
        {
            return _outwardRepository.GenerateTagNoAsync(financeYearId, branchId, itemTypeId, "GoldsmithReturn");
        }

        public Task<List<AvailableInwardDetailModel>> GetAvailableInwardDetailsAsync()
        {
            return _outwardRepository.GetAvailableInwardDetailsAsync();
        }

        public Task<InwardDetailForOutwardModel?> GetInwardDetailByIdAsync(long iwdDetailId)
        {
            return _outwardRepository.GetInwardDetailByIdAsync(iwdDetailId);
        }

        private static int GetHeaderItemTypeId(OutwardHeader model)
        {
            return model.outward_detail?.Select(x => x.owd_item_type_id).FirstOrDefault() ?? 0;
        }

        private static List<OutwardDetail> CleanDetails(IEnumerable<OutwardDetail>? items, OutwardHeader model)
        {
            var list = (items ?? new List<OutwardDetail>()).ToList();

            foreach (var item in list)
            {
                item.owd_quantity = item.owd_quantity <= 0 ? 1 : item.owd_quantity;
                item.owd_uom_id ??= 1;
                item.owd_issue_weight ??= item.owd_net_weight;
                item.owd_received_weight ??= GetReceivedWeight(model.owh_transaction_type, item);
                item.owd_expected_balance_weight ??= CalculateExpectedBalance(item);
                item.owd_loss_weight ??= CalculateLossWeight(item);
                item.owd_excess_weight ??= CalculateExcessWeight(item);
            }

            return list;
        }

        private static void ValidateHeader(OutwardHeader model, bool isReturn)
        {
            if (model == null)
            {
                throw new ArgumentException("Invalid outward model.");
            }

            if (model.owh_date == default)
            {
                throw new ArgumentException("Date is required.");
            }

            if (model.owh_party_id <= 0)
            {
                throw new ArgumentException("Party is required.");
            }

            if (model.owh_finance_year_id <= 0)
            {
                throw new ArgumentException("Finance year is required.");
            }

            if (model.owh_branch_id <= 0)
            {
                throw new ArgumentException("Branch is required.");
            }

            if (model.outward_detail == null || !model.outward_detail.Any())
            {
                throw new ArgumentException("At least one detail row is required.");
            }

            if (model.outward_detail.Any(x => x.owd_inward_detail_id <= 0))
            {
                throw new ArgumentException("Each outward detail must contain a valid inward detail id.");
            }
        }

        private static void PrepareNewDetails(List<OutwardDetail> details, OutwardHeader header, int userId)
        {
            var serialNo = 1;

            foreach (var item in details)
            {
                item.owd_header_id = header.owh_id;
                item.owd_serial_no = serialNo.ToString();
                item.owd_quantity = item.owd_quantity <= 0 ? 1 : item.owd_quantity;
                item.owd_finance_year_id = header.owh_finance_year_id;
                item.owd_branch_id = header.owh_branch_id;
                item.owd_created_by = userId;
                item.owd_created_date = DateTime.Now;
                item.owd_modified_by = null;
                item.owd_modified_date = null;
                item.owd_issue_weight ??= item.owd_net_weight;
                item.owd_received_weight ??= GetReceivedWeight(header.owh_transaction_type, item);
                item.owd_expected_balance_weight = CalculateExpectedBalance(item);
                item.owd_loss_weight = CalculateLossWeight(item);
                item.owd_excess_weight = CalculateExcessWeight(item);
                serialNo++;
            }
        }

        private static OutwardDetail CreateDetail(OutwardDetail source, OutwardHeader header, int userId, int serialNo)
        {
            var detail = new OutwardDetail();
            MapDetail(detail, source, header, serialNo);
            detail.owd_created_by = userId;
            detail.owd_created_date = DateTime.Now;
            detail.owd_modified_by = null;
            detail.owd_modified_date = null;
            return detail;
        }

        private static void MapDetail(OutwardDetail target, OutwardDetail source, OutwardHeader header, int serialNo)
        {
            target.owd_header_id = header.owh_id;
            target.owd_inward_detail_id = source.owd_inward_detail_id;
            target.owd_serial_no = serialNo.ToString();
            target.owd_item_category_id = source.owd_item_category_id;
            target.owd_item_type_id = source.owd_item_type_id;
            target.owd_purity_id = source.owd_purity_id;
            target.owd_purity_percent = source.owd_purity_percent;
            target.owd_is_old_gold = source.owd_is_old_gold;
            target.owd_quantity = source.owd_quantity <= 0 ? 1 : source.owd_quantity;
            target.owd_uom_id = source.owd_uom_id ?? 1;
            target.owd_description = source.owd_description;
            target.owd_grams = source.owd_grams;
            target.owd_stone_weight = source.owd_stone_weight;
            target.owd_dust_weight = source.owd_dust_weight;
            target.owd_less_weight = source.owd_less_weight;
            target.owd_gross_weight = source.owd_gross_weight;
            target.owd_wastage_percentage = source.owd_wastage_percentage;
            target.owd_wastage_grams = source.owd_wastage_grams;
            target.owd_net_weight = source.owd_net_weight;
            target.owd_grams_value = source.owd_grams_value;
            target.owd_making_percentage = source.owd_making_percentage;
            target.owd_making_per_gram = source.owd_making_per_gram;
            target.owd_making_charges = source.owd_making_charges;
            target.owd_gross_amount = source.owd_gross_amount;
            target.owd_gst_percentage = source.owd_gst_percentage;
            target.owd_gst_value = source.owd_gst_value;
            target.owd_net_amount = source.owd_net_amount;
            target.owd_rate_per_gram = source.owd_rate_per_gram;
            target.owd_pure_weight = source.owd_pure_weight;
            target.owd_item_value = source.owd_item_value;
            target.owd_image_path = source.owd_image_path;
            target.owd_issue_weight = source.owd_issue_weight ?? source.owd_net_weight;
            target.owd_received_weight = source.owd_received_weight ?? GetReceivedWeight(header.owh_transaction_type, source);
            target.owd_expected_balance_weight = source.owd_expected_balance_weight ?? CalculateExpectedBalance(source);
            target.owd_loss_weight = source.owd_loss_weight ?? CalculateLossWeight(source);
            target.owd_excess_weight = source.owd_excess_weight ?? CalculateExcessWeight(source);
            target.owd_tag_no = source.owd_tag_no;
            target.owd_finance_year_id = header.owh_finance_year_id;
            target.owd_branch_id = header.owh_branch_id;
        }

        private void ValidateReturnQuantities(long outwardId, OutwardHeader model)
        {
            var issuedLookup = _db.OutwardDetail
                .Where(x => x.owd_header_id == outwardId)
                .GroupBy(x => x.owd_inward_detail_id)
                .Select(g => new { InwardDetailId = g.Key, Issued = g.Sum(x => x.owd_net_weight) })
                .ToDictionary(x => x.InwardDetailId, x => x.Issued);

            var alreadyReturnedLookup =
                (from h in _db.OutwardHeader
                 join d in _db.OutwardDetail on h.owh_id equals d.owd_header_id
                 where h.owh_transaction_type == "GoldsmithReturn"
                    && h.owh_reference_no == outwardId.ToString()
                 group d by d.owd_inward_detail_id into g
                 select new { InwardDetailId = g.Key, Returned = g.Sum(x => x.owd_net_weight) })
                .ToDictionary(x => x.InwardDetailId, x => x.Returned);

            var current = (model.outward_detail ?? new List<OutwardDetail>())
                .GroupBy(x => x.owd_inward_detail_id)
                .Select(g => new { InwardDetailId = g.Key, Returned = g.Sum(x => x.owd_net_weight) })
                .ToList();

            foreach (var item in current)
            {
                var issued = issuedLookup.ContainsKey(item.InwardDetailId) ? issuedLookup[item.InwardDetailId] : 0;
                var prior = alreadyReturnedLookup.ContainsKey(item.InwardDetailId) ? alreadyReturnedLookup[item.InwardDetailId] : 0;

                if (issued <= 0)
                {
                    throw new ArgumentException($"Invalid outward source for inward detail id {item.InwardDetailId}.");
                }

                if (item.Returned + prior > issued)
                {
                    throw new ArgumentException($"Return quantity exceeds outward issued quantity for inward detail id {item.InwardDetailId}.");
                }
            }
        }

        private async Task ReplaceStockEntriesAsync(OutwardHeader model, int userId)
        {
            var transactionType = model.owh_transaction_type == "GoldsmithReturn"
                ? "GoldsmithReturn"
                : "GoldsmithOutward";

            var existing = await _db.Stock
                .Where(x => x.StkRefNo == model.owh_id && x.StkTransactionType == transactionType)
                .ToListAsync();

            if (existing.Count > 0)
            {
                _db.Stock.RemoveRange(existing);
                await _db.SaveChangesAsync();
            }

            var rows = (model.outward_detail ?? new List<OutwardDetail>())
                .GroupBy(x => new { x.owd_item_type_id, x.owd_uom_id, x.owd_rate_per_gram })
                .Select(g => new Stock
                {
                    StkProductId = g.Key.owd_item_type_id,
                    StkUomId = g.Key.owd_uom_id,
                    StkRefFinanceYearId = model.owh_finance_year_id,
                    StkOldQuantity = 0,
                    StkPurchaseQuantity = 0,
                    StkSalesQuantity = transactionType == "GoldsmithOutward" ? g.Sum(x => x.owd_net_weight) : 0,
                    StkPurchaseReturnQuantity = transactionType == "GoldsmithReturn" ? g.Sum(x => x.owd_net_weight) : 0,
                    StkSalesReturnQuantity = 0,
                    StkCorrectionQuantity = 0,
                    StkRefNo = model.owh_id,
                    StkTransactionType = transactionType,
                    StkPartyId = model.owh_party_id > int.MaxValue ? null : (int?)model.owh_party_id,
                    StkProductRate = g.Key.owd_rate_per_gram,
                    StkBranchId = model.owh_branch_id,
                    StkCreatedBy = userId,
                    StkCreatedDate = DateTime.Now,
                    StkModifiedBy = null,
                    StkModifiedDate = null
                })
                .ToList();

            if (rows.Count > 0)
            {
                await _db.Stock.AddRangeAsync(rows);
                await _db.SaveChangesAsync();
            }
        }

        private static decimal? CalculateExpectedBalance(OutwardDetail detail)
        {
            var issue = detail.owd_issue_weight ?? detail.owd_net_weight;
            var received = detail.owd_received_weight ?? 0;
            return issue - received;
        }

        private static decimal? CalculateLossWeight(OutwardDetail detail)
        {
            var issue = detail.owd_issue_weight ?? detail.owd_net_weight;
            var received = detail.owd_received_weight ?? 0;
            return issue > received ? issue - received : 0;
        }

        private static decimal? CalculateExcessWeight(OutwardDetail detail)
        {
            var issue = detail.owd_issue_weight ?? detail.owd_net_weight;
            var received = detail.owd_received_weight ?? 0;
            return received > issue ? received - issue : 0;
        }

        private static decimal? GetReceivedWeight(string transactionType, OutwardDetail detail)
        {
            return transactionType == "GoldsmithReturn"
                ? (detail.owd_received_weight ?? detail.owd_net_weight)
                : detail.owd_received_weight;
        }
    }
}