using eQ.Gold.Vista.API.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace eQ.Gold.Vista.API.Controllers
{
    [Route("[action]")]
    [ApiController]
    public class ReportController : BaseApiController
    {
        private readonly GoldVistaDbContext _dbContext;
        private readonly ILogger _logger;

        public ReportController(GoldVistaDbContext dbContext, ILoggerFactory loggerFactory)
        {
            _dbContext = dbContext;
            _logger = loggerFactory.CreateLogger(GetType());
        }

        [HttpGet]
        public async Task<ActionResult> GetCurrentStockReport(
            [FromQuery] int? productId,
            [FromQuery] int? groupId,
            [FromQuery] string? itemLike,
            [FromQuery] string? itemCode,
            [FromQuery] int? branchId,
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate)
        {
            try
            {
                if (fromDate.HasValue && toDate.HasValue && fromDate.Value.Date > toDate.Value.Date)
                {
                    return BadRequest(new
                    {
                        success = "false",
                        message = "FromDate cannot be greater than ToDate.",
                        data = (object?)null
                    });
                }

                var stockQuery =
                    from stock in _dbContext.Stock.AsNoTracking()
                    join product in _dbContext.Products.AsNoTracking() on stock.StkProductId equals product.ProductId
                    join productGroupJoin in _dbContext.ProductGroups.AsNoTracking() on product.ProductGroupId equals (int?)productGroupJoin.ProductGroupId into productGroupLeft
                    from productGroup in productGroupLeft.DefaultIfEmpty()
                    join measurementJoin in _dbContext.Measurements.AsNoTracking() on stock.StkUomId equals (int?)measurementJoin.MsrId into measurementLeft
                    from measurement in measurementLeft.DefaultIfEmpty()
                    join branchJoin in _dbContext.branches.AsNoTracking() on stock.StkBranchId equals branchJoin.BrnId into branchLeft
                    from branch in branchLeft.DefaultIfEmpty()
                    select new
                    {
                        stock.StkProductId,
                        stock.StkUomId,
                        stock.StkBranchId,
                        stock.StkCreatedDate,
                        stock.StkOldQuantity,
                        stock.StkPurchaseQuantity,
                        stock.StkSalesQuantity,
                        stock.StkPurchaseReturnQuantity,
                        stock.StkSalesReturnQuantity,
                        stock.StkCorrectionQuantity,
                        stock.StkProductRate,
                        ProductId = product.ProductId,
                        product.ProductCode,
                        product.ProductName,
                        product.ProductGroupId,
                        GroupName = productGroup != null ? productGroup.ProductGroupName : null,
                        UomName = measurement != null ? measurement.MsrName : null,
                        UomShortName = measurement != null ? measurement.MsrShortName : null,
                        BranchName = branch != null ? branch.BrnName : null
                    };

                if (productId.HasValue && productId.Value > 0)
                {
                    stockQuery = stockQuery.Where(x => x.ProductId == productId.Value);
                }

                if (groupId.HasValue && groupId.Value > 0)
                {
                    stockQuery = stockQuery.Where(x => x.ProductGroupId == groupId.Value);
                }

                if (!string.IsNullOrWhiteSpace(itemLike))
                {
                    var itemLikeValue = itemLike.Trim();
                    stockQuery = stockQuery.Where(x => x.ProductName.Contains(itemLikeValue));
                }

                if (!string.IsNullOrWhiteSpace(itemCode))
                {
                    var itemCodeValue = itemCode.Trim();
                    stockQuery = stockQuery.Where(x => x.ProductCode != null && x.ProductCode.Contains(itemCodeValue));
                }

                if (branchId.HasValue && branchId.Value > 0)
                {
                    stockQuery = stockQuery.Where(x => x.StkBranchId == branchId.Value);
                }

                if (fromDate.HasValue)
                {
                    var fromDateValue = fromDate.Value.Date;
                    stockQuery = stockQuery.Where(x => x.StkCreatedDate >= fromDateValue);
                }

                if (toDate.HasValue)
                {
                    var toDateExclusive = toDate.Value.Date.AddDays(1);
                    stockQuery = stockQuery.Where(x => x.StkCreatedDate < toDateExclusive);
                }

                var reportItems = await stockQuery
                    .GroupBy(x => new
                    {
                        x.ProductId,
                        x.ProductCode,
                        x.ProductName,
                        x.ProductGroupId,
                        x.GroupName,
                        x.StkUomId,
                        x.UomName,
                        x.UomShortName,
                        x.StkBranchId,
                        x.BranchName
                    })
                    .Select(g => new CurrentStockReportItem
                    {
                        ProductId = g.Key.ProductId,
                        GroupId = g.Key.ProductGroupId,
                        GroupName = g.Key.GroupName,
                        ItemCode = g.Key.ProductCode,
                        ItemName = g.Key.ProductName,
                        UomId = g.Key.StkUomId,
                        UomName = g.Key.UomName,
                        UomShortName = g.Key.UomShortName,
                        BranchId = g.Key.StkBranchId,
                        BranchName = g.Key.BranchName,
                        OldQuantity = g.Sum(x => x.StkOldQuantity),
                        PurchaseQuantity = g.Sum(x => x.StkPurchaseQuantity),
                        SalesQuantity = g.Sum(x => x.StkSalesQuantity),
                        PurchaseReturnQuantity = g.Sum(x => x.StkPurchaseReturnQuantity),
                        SalesReturnQuantity = g.Sum(x => x.StkSalesReturnQuantity),
                        CorrectionQuantity = g.Sum(x => x.StkCorrectionQuantity),
                        CurrentStock = g.Sum(x =>
                            x.StkOldQuantity +
                            x.StkPurchaseQuantity +
                            x.StkSalesReturnQuantity +
                            x.StkCorrectionQuantity -
                            x.StkSalesQuantity -
                            x.StkPurchaseReturnQuantity),
                        Rate = g.OrderByDescending(x => x.StkCreatedDate)
                            .Select(x => x.StkProductRate ?? 0m)
                            .FirstOrDefault()
                    })
                    .OrderBy(x => x.GroupName)
                    .ThenBy(x => x.ItemName)
                    .ToListAsync();

                var companyDetails = await _dbContext.branches
                    .AsNoTracking()
                    .Where(x => (!branchId.HasValue || branchId.Value <= 0 || x.BrnId == branchId.Value)
                        && (x.BrnIsActive == null || x.BrnIsActive.Value))
                    .OrderByDescending(x => x.BrnIsDefault ?? false)
                    .ThenBy(x => x.BrnId)
                    .Select(x => new CompanyDetailsDto
                    {
                        BranchId = x.BrnId,
                        BranchCode = x.BrnCode,
                        CompanyName = x.BrnName,
                        StallName = x.BrnStallName,
                        ContactNo = x.BrnContactNo,
                        GstNo = x.BrnGstNo,
                        PanNo = x.BrnPanNo,
                        IsDefault = x.BrnIsDefault ?? false,
                        IsGstBill = x.BrnIsGstBill ?? false
                    })
                    .FirstOrDefaultAsync();

                var response = new CurrentStockReportResponse
                {
                    CompanyDetails = companyDetails,
                    FromDate = fromDate?.Date,
                    ToDate = toDate?.Date,
                    TotalRecords = reportItems.Count,
                    Items = reportItems
                };

                return Ok(new
                {
                    success = "true",
                    message = reportItems.Count > 0 ? "Current stock report generated successfully." : "No stock records found.",
                    data = response
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while generating current stock report");
                return StatusCode(500, new
                {
                    success = "false",
                    message = "An error occurred while processing your request.",
                    data = (object?)null
                });
            }
        }

        [HttpGet]
        public async Task<ActionResult> InwardReport(
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate,
            [FromQuery] int? partyId,
            [FromQuery] int? productCategory,
            [FromQuery] string? tagNo)
        {
            try
            {
                if (fromDate.HasValue && toDate.HasValue && fromDate.Value.Date > toDate.Value.Date)
                {
                    return BadRequest(new
                    {
                        success = "false",
                        message = "FromDate cannot be greater than ToDate.",
                        data = (object?)null
                    });
                }

                var inwardQuery =
                    from header in _dbContext.InwardHeader.AsNoTracking()
                    join detail in _dbContext.InwardDetail.AsNoTracking() on header.IwhId equals detail.IwdHeaderId
                    join partyJoin in _dbContext.Parties.AsNoTracking() on header.IwhPartyId equals (long)partyJoin.PartyId into partyLeft
                    from party in partyLeft.DefaultIfEmpty()
                    join product in _dbContext.Products.AsNoTracking() on detail.IwdItemTypeId equals product.ProductId
                    join groupJoin in _dbContext.ProductGroups.AsNoTracking() on product.ProductGroupId equals (int?)groupJoin.ProductGroupId into groupLeft
                    from productGroup in groupLeft.DefaultIfEmpty()
                    select new
                    {
                        HeaderId = header.IwhId,
                        header.IwhNo,
                        header.iwhFullNo,
                        header.IwhDate,
                        header.IwhTagNo,
                        header.IwhPartyId,
                        header.IwhReferenceNo,
                        header.IwhBranchId,
                        header.iwhFinanceYearId,
                        header.IwhRemarks,
                        header.IwhStatus,
                        header.IwhIsActive,
                        DetailId = detail.IwdDetailId,
                        detail.IwdHeaderId,
                        detail.IwdSerialNo,
                        detail.IwdItemCategoryId,
                        detail.IwdItemTypeId,
                        detail.IwdDescription,
                        detail.IwdGrossWeight,
                        detail.IwdStoneWeight,
                        detail.IwdDustWeight,
                        detail.IwdLessWeight,
                        detail.IwdNetWeight,
                        detail.IwdPureWeight,
                        detail.IwdQuantity,
                        detail.IwdUomId,
                        detail.IwdRatePerGram,
                        detail.IwdItemValue,
                        detail.iwdNetAmount,
                        detail.IwdCreatedDate,
                        PartyName = party != null ? party.PartyName : null,
                        ProductId = product.ProductId,
                        ProductName = product.ProductName,
                        ProductCode = product.ProductCode,
                        ProductGroupId = product.ProductGroupId,
                        ProductGroupName = productGroup != null ? productGroup.ProductGroupName : null
                    };

                if (fromDate.HasValue)
                {
                    var fromDateValue = fromDate.Value.Date;
                    inwardQuery = inwardQuery.Where(x => x.IwhDate >= fromDateValue);
                }

                if (toDate.HasValue)
                {
                    var toDateExclusive = toDate.Value.Date.AddDays(1);
                    inwardQuery = inwardQuery.Where(x => x.IwhDate < toDateExclusive);
                }

                if (partyId.HasValue && partyId.Value > 0)
                {
                    inwardQuery = inwardQuery.Where(x => x.IwhPartyId == partyId.Value);
                }

                if (productCategory.HasValue && productCategory.Value > 0)
                {
                    inwardQuery = inwardQuery.Where(x => x.ProductGroupId == productCategory.Value);
                }

                if (!string.IsNullOrWhiteSpace(tagNo))
                {
                    var tagNoValue = tagNo.Trim();
                    inwardQuery = inwardQuery.Where(x => x.IwdSerialNo != null && x.IwdSerialNo.Contains(tagNoValue));
                }

                var reportRows = await inwardQuery
                    .OrderByDescending(x => x.IwhDate)
                    .ThenByDescending(x => x.HeaderId)
                    .ThenBy(x => x.DetailId)
                    .ToListAsync();

                var response = reportRows
                    .GroupBy(x => new
                    {
                        x.HeaderId,
                        x.IwhNo,
                        x.iwhFullNo,
                        x.IwhDate,
                        x.IwhTagNo,
                        x.IwhPartyId,
                        x.PartyName,
                        x.IwhReferenceNo,
                        x.IwhBranchId,
                        x.iwhFinanceYearId,
                        x.IwhRemarks,
                        x.IwhStatus,
                        x.IwhIsActive
                    })
                    .Select(g => new InwardReportHeaderDto
                    {
                        InwardId = g.Key.HeaderId,
                        InwardNo = g.Key.IwhNo,
                        InwardFullNo = g.Key.iwhFullNo,
                        InwardDate = g.Key.IwhDate,
                        HeaderTagNo = g.Key.IwhTagNo,
                        PartyId = (int)g.Key.IwhPartyId,
                        PartyName = g.Key.PartyName,
                        ReferenceNo = g.Key.IwhReferenceNo,
                        BranchId = g.Key.IwhBranchId,
                        FinanceYearId = g.Key.iwhFinanceYearId,
                        Remarks = g.Key.IwhRemarks,
                        Status = g.Key.IwhStatus,
                        IsActive = g.Key.IwhIsActive,
                        Details = g.Select(d => new InwardReportDetailDto
                        {
                            DetailId = d.DetailId,
                            HeaderId = d.IwdHeaderId,
                            TagNo = d.IwdSerialNo,
                            ItemCategoryId = d.IwdItemCategoryId,
                            ProductId = d.ProductId,
                            ProductCode = d.ProductCode,
                            ProductName = d.ProductName,
                            ProductGroupId = d.ProductGroupId,
                            ProductGroupName = d.ProductGroupName,
                            Description = d.IwdDescription,
                            GrossWeight = d.IwdGrossWeight,
                            StoneWeight = d.IwdStoneWeight,
                            DustWeight = d.IwdDustWeight,
                            LessWeight = d.IwdLessWeight,
                            NetWeight = d.IwdNetWeight,
                            PureWeight = d.IwdPureWeight,
                            Quantity = d.IwdQuantity,
                            UomId = d.IwdUomId,
                            RatePerGram = d.IwdRatePerGram,
                            ItemValue = d.IwdItemValue,
                            NetAmount = d.iwdNetAmount,
                            CreatedDate = d.IwdCreatedDate
                        }).ToList()
                    })
                    .OrderByDescending(x => x.InwardDate)
                    .ThenByDescending(x => x.InwardId)
                    .ToList();

                return Ok(new
                {
                    success = "true",
                    message = response.Count > 0 ? "Inward report generated successfully." : "No inward records found.",
                    data = new InwardReportResponse
                    {
                        FromDate = fromDate?.Date,
                        ToDate = toDate?.Date,
                        PartyId = partyId,
                        ProductCategory = productCategory,
                        TagNo = tagNo,
                        TotalHeaders = response.Count,
                        TotalDetails = response.Sum(x => x.Details.Count),
                        Headers = response
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while generating inward report");
                return StatusCode(500, new
                {
                    success = "false",
                    message = "An error occurred while processing your request.",
                    data = (object?)null
                });
            }
        }

        [HttpGet]
        public async Task<ActionResult> SalesReport(
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate,
            [FromQuery] int? partyId,
            [FromQuery] int? productCategory,
            [FromQuery] string? tagNo)
        {
            try
            {
                if (fromDate.HasValue && toDate.HasValue && fromDate.Value.Date > toDate.Value.Date)
                {
                    return BadRequest(new
                    {
                        success = "false",
                        message = "FromDate cannot be greater than ToDate.",
                        data = (object?)null
                    });
                }

                var salesQuery =
                    from header in _dbContext.salesHeader.AsNoTracking()
                    join detail in _dbContext.salesDetail.AsNoTracking() on header.sihId equals detail.sidHeaderId
                    join partyJoin in _dbContext.Parties.AsNoTracking() on header.sihPartyId equals (long)partyJoin.PartyId into partyLeft
                    from party in partyLeft.DefaultIfEmpty()
                    join product in _dbContext.Products.AsNoTracking() on detail.sidItemTypeId equals product.ProductId
                    join groupJoin in _dbContext.ProductGroups.AsNoTracking() on product.ProductGroupId equals (int?)groupJoin.ProductGroupId into groupLeft
                    from productGroup in groupLeft.DefaultIfEmpty()
                    select new
                    {
                        HeaderId = header.sihId,
                        header.sihNo,
                        header.sihFullNo,
                        header.sihDate,
                        header.sihTagNo,
                        header.sihPartyId,
                        header.sihInwardId,
                        header.sihReferenceNo,
                        header.sihBranchId,
                        header.sihFinanceYearId,
                        header.sihRemarks,
                        header.sihBillingAddress,
                        header.sihShippingAddress,
                        header.sihGstNo,
                        header.sihPanNo,
                        header.sihPhoneNo,
                        header.sihStatus,
                        header.sihIsActive,
                        DetailId = detail.sidDetailId,
                        detail.sidHeaderId,
                        detail.sidSerialNo,
                        detail.sidItemCategoryId,
                        detail.sidItemTypeId,
                        detail.sidDescription,
                        detail.sidGrossWeight,
                        detail.sidStoneWeight,
                        detail.sidDustWeight,
                        detail.sidLessWeight,
                        detail.sidNetWeight,
                        detail.sidPureWeight,
                        detail.sidQuantity,
                        detail.sidUomId,
                        detail.sidRatePerGram,
                        detail.sidItemValue,
                        detail.sidNetAmount,
                        detail.sidCreatedDate,
                        PartyName = party != null ? party.PartyName : null,
                        ProductId = product.ProductId,
                        ProductName = product.ProductName,
                        ProductCode = product.ProductCode,
                        ProductGroupId = product.ProductGroupId,
                        ProductGroupName = productGroup != null ? productGroup.ProductGroupName : null
                    };

                if (fromDate.HasValue)
                {
                    var fromDateValue = fromDate.Value.Date;
                    salesQuery = salesQuery.Where(x => x.sihDate >= fromDateValue);
                }

                if (toDate.HasValue)
                {
                    var toDateExclusive = toDate.Value.Date.AddDays(1);
                    salesQuery = salesQuery.Where(x => x.sihDate < toDateExclusive);
                }

                if (partyId.HasValue && partyId.Value > 0)
                {
                    salesQuery = salesQuery.Where(x => x.sihPartyId == partyId.Value);
                }

                if (productCategory.HasValue && productCategory.Value > 0)
                {
                    salesQuery = salesQuery.Where(x => x.ProductGroupId == productCategory.Value);
                }

                if (!string.IsNullOrWhiteSpace(tagNo))
                {
                    var tagNoValue = tagNo.Trim();
                    salesQuery = salesQuery.Where(x => x.sidSerialNo != null && x.sidSerialNo.Contains(tagNoValue));
                }

                var reportRows = await salesQuery
                    .OrderByDescending(x => x.sihDate)
                    .ThenByDescending(x => x.HeaderId)
                    .ThenBy(x => x.DetailId)
                    .ToListAsync();

                var response = reportRows
                    .GroupBy(x => new
                    {
                        x.HeaderId,
                        x.sihNo,
                        x.sihFullNo,
                        x.sihDate,
                        x.sihTagNo,
                        x.sihPartyId,
                        x.PartyName,
                        x.sihInwardId,
                        x.sihReferenceNo,
                        x.sihBranchId,
                        x.sihFinanceYearId,
                        x.sihRemarks,
                        x.sihBillingAddress,
                        x.sihShippingAddress,
                        x.sihGstNo,
                        x.sihPanNo,
                        x.sihPhoneNo,
                        x.sihStatus,
                        x.sihIsActive
                    })
                    .Select(g => new SalesReportHeaderDto
                    {
                        SalesId = g.Key.HeaderId,
                        SalesNo = g.Key.sihNo,
                        SalesFullNo = g.Key.sihFullNo,
                        SalesDate = g.Key.sihDate,
                        HeaderTagNo = g.Key.sihTagNo,
                        PartyId = (int)g.Key.sihPartyId,
                        PartyName = g.Key.PartyName,
                        InwardId = g.Key.sihInwardId,
                        ReferenceNo = g.Key.sihReferenceNo,
                        BranchId = g.Key.sihBranchId,
                        FinanceYearId = g.Key.sihFinanceYearId,
                        Remarks = g.Key.sihRemarks,
                        BillingAddress = g.Key.sihBillingAddress,
                        ShippingAddress = g.Key.sihShippingAddress,
                        GstNo = g.Key.sihGstNo,
                        PanNo = g.Key.sihPanNo,
                        PhoneNo = g.Key.sihPhoneNo,
                        Status = g.Key.sihStatus,
                        IsActive = g.Key.sihIsActive,
                        Details = g.Select(d => new SalesReportDetailDto
                        {
                            DetailId = d.DetailId,
                            HeaderId = d.sidHeaderId,
                            TagNo = d.sidSerialNo,
                            ItemCategoryId = d.sidItemCategoryId,
                            ProductId = d.ProductId,
                            ProductCode = d.ProductCode,
                            ProductName = d.ProductName,
                            ProductGroupId = d.ProductGroupId,
                            ProductGroupName = d.ProductGroupName,
                            Description = d.sidDescription,
                            GrossWeight = d.sidGrossWeight,
                            StoneWeight = d.sidStoneWeight,
                            DustWeight = d.sidDustWeight,
                            LessWeight = d.sidLessWeight,
                            NetWeight = d.sidNetWeight,
                            PureWeight = d.sidPureWeight,
                            Quantity = d.sidQuantity,
                            UomId = d.sidUomId,
                            RatePerGram = d.sidRatePerGram,
                            ItemValue = d.sidItemValue,
                            NetAmount = d.sidNetAmount,
                            CreatedDate = d.sidCreatedDate
                        }).ToList()
                    })
                    .OrderByDescending(x => x.SalesDate)
                    .ThenByDescending(x => x.SalesId)
                    .ToList();

                return Ok(new
                {
                    success = "true",
                    message = response.Count > 0 ? "Sales report generated successfully." : "No sales records found.",
                    data = new SalesReportResponse
                    {
                        FromDate = fromDate?.Date,
                        ToDate = toDate?.Date,
                        PartyId = partyId,
                        ProductCategory = productCategory,
                        TagNo = tagNo,
                        TotalHeaders = response.Count,
                        TotalDetails = response.Sum(x => x.Details.Count),
                        Headers = response
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while generating sales report");
                return StatusCode(500, new
                {
                    success = "false",
                    message = "An error occurred while processing your request.",
                    data = (object?)null
                });
            }
        }

        [HttpGet]
        public async Task<ActionResult> TagwiseReport(
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate,
            [FromQuery] int financeYearId,
            [FromQuery] string? tagNo)
        {
            try
            {
                if (fromDate.HasValue && toDate.HasValue && fromDate.Value.Date > toDate.Value.Date)
                {
                    return BadRequest(new
                    {
                        success = "false",
                        message = "FromDate cannot be greater than ToDate.",
                        data = (object?)null
                    });
                }

                if (financeYearId <= 0)
                {
                    return BadRequest(new
                    {
                        success = "false",
                        message = "FinanceYearId is required and must be greater than zero.",
                        data = (object?)null
                    });
                }

                var query =
                    from inwardHeader in _dbContext.InwardHeader.AsNoTracking()
                    join inwardDetail in _dbContext.InwardDetail.AsNoTracking() on inwardHeader.IwhId equals inwardDetail.IwdHeaderId
                    join salesDetailJoin in _dbContext.salesDetail.AsNoTracking() on inwardDetail.IwdSerialNo equals salesDetailJoin.sidSerialNo into salesDetailLeft
                    from salesDetail in salesDetailLeft.DefaultIfEmpty()
                    join partyJoin in _dbContext.Parties.AsNoTracking() on inwardHeader.IwhPartyId equals (long)partyJoin.PartyId into partyLeft
                    from party in partyLeft.DefaultIfEmpty()
                    join productJoin in _dbContext.Products.AsNoTracking() on inwardDetail.IwdItemTypeId equals productJoin.ProductId into productLeft
                    from product in productLeft.DefaultIfEmpty()
                    join productGroupJoin in _dbContext.ProductGroups.AsNoTracking() on product.ProductGroupId equals (int?)productGroupJoin.ProductGroupId into productGroupLeft
                    from productGroup in productGroupLeft.DefaultIfEmpty()
                    select new
                    {
                        Date = inwardHeader.IwhDate,
                        PartyName = party != null ? party.PartyName : null,
                        InwardNo = inwardHeader.IwhNo,
                        TagNo = inwardDetail.IwdSerialNo,
                        CategoryName = productGroup != null ? productGroup.ProductGroupName : null,
                        ProductName = product != null ? product.ProductName : null,
                        inwardDetail.IwdPurityId,
                        inwardDetail.IwdGrossWeight,
                        inwardDetail.iwdWastageGrams,
                        inwardDetail.siWastagePercentage,
                        PurchaseValue = inwardDetail.IwdItemValue,
                        SalesValue = salesDetail != null ? salesDetail.sidItemValue : null,
                        inwardHeader.iwhFinanceYearId,
                        SalesSerialNo = salesDetail != null ? salesDetail.sidSerialNo : null
                    };

                if (fromDate.HasValue)
                {
                    var fromDateValue = fromDate.Value.Date;
                    query = query.Where(x => x.Date >= fromDateValue);
                }

                if (toDate.HasValue)
                {
                    var toDateExclusive = toDate.Value.Date.AddDays(1);
                    query = query.Where(x => x.Date < toDateExclusive);
                }

                query = query.Where(x => x.iwhFinanceYearId == financeYearId);

                if (!string.IsNullOrWhiteSpace(tagNo))
                {
                    var trimmedTagNo = tagNo.Trim();
                    query = query.Where(x => x.TagNo == trimmedTagNo);
                }

                var rows = await query
                    .OrderByDescending(x => x.Date)
                    .ToListAsync();

                var items = rows.Select(x =>
                {
                    decimal? profitLossAmount = x.SalesSerialNo == null || x.SalesValue == null || x.PurchaseValue == null
                        ? null
                        : x.SalesValue.Value - x.PurchaseValue.Value;

                    string profitLossDisplay;
                    if (x.SalesSerialNo == null)
                    {
                        profitLossDisplay = "N/A";
                    }
                    else if (!profitLossAmount.HasValue)
                    {
                        profitLossDisplay = "0";
                    }
                    else if (profitLossAmount.Value > 0)
                    {
                        profitLossDisplay = $"+{profitLossAmount.Value}";
                    }
                    else
                    {
                        profitLossDisplay = profitLossAmount.Value.ToString();
                    }

                    string profitLossStatus;
                    if (x.SalesSerialNo == null)
                    {
                        profitLossStatus = "Available";
                    }
                    else if ((x.SalesValue ?? 0m) > (x.PurchaseValue ?? 0m))
                    {
                        profitLossStatus = "Profit";
                    }
                    else if ((x.SalesValue ?? 0m) < (x.PurchaseValue ?? 0m))
                    {
                        profitLossStatus = "Loss";
                    }
                    else
                    {
                        profitLossStatus = "No Profit No Loss";
                    }

                    return new TagwiseReportItem
                    {
                        Date = x.Date,
                        PartyName = x.PartyName,
                        InwardNo = x.InwardNo,
                        TagNo = x.TagNo,
                        CategoryName = x.CategoryName,
                        ProductName = x.ProductName,
                        PurityId = x.IwdPurityId,
                        GrossWeight = x.IwdGrossWeight,
                        WastageGrams = x.iwdWastageGrams,
                        WastagePercentage = x.siWastagePercentage,
                        PurchaseValue = x.PurchaseValue,
                        SalesValue = x.SalesValue,
                        ProfitLossAmount = profitLossAmount,
                        ProfitLossDisplay = profitLossDisplay,
                        ProfitLossStatus = profitLossStatus
                    };
                }).ToList();

                return Ok(new
                {
                    success = "true",
                    message = items.Count > 0 ? "Tagwise report generated successfully." : "No tag stock records found.",
                    data = new TagwiseReportResponse
                    {
                        FromDate = fromDate?.Date,
                        ToDate = toDate?.Date,
                        FinanceYearId = financeYearId,
                        TagNo = tagNo,
                        TotalRecords = items.Count,
                        Items = items
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while generating tagwise report");
                return StatusCode(500, new
                {
                    success = "false",
                    message = "An error occurred while processing your request.",
                    data = (object?)null
                });
            }
        }

        public sealed class CurrentStockReportResponse
        {
            public CompanyDetailsDto? CompanyDetails { get; set; }
            public DateTime? FromDate { get; set; }
            public DateTime? ToDate { get; set; }
            public int TotalRecords { get; set; }
            public List<CurrentStockReportItem> Items { get; set; } = new();
        }

        public sealed class CompanyDetailsDto
        {
            public int BranchId { get; set; }
            public string? BranchCode { get; set; }
            public string? CompanyName { get; set; }
            public string? StallName { get; set; }
            public string? ContactNo { get; set; }
            public string? GstNo { get; set; }
            public string? PanNo { get; set; }
            public bool IsDefault { get; set; }
            public bool IsGstBill { get; set; }
        }

        public sealed class CurrentStockReportItem
        {
            public int ProductId { get; set; }
            public int? GroupId { get; set; }
            public string? GroupName { get; set; }
            public string? ItemCode { get; set; }
            public string ItemName { get; set; } = string.Empty;
            public int? UomId { get; set; }
            public string? UomName { get; set; }
            public string? UomShortName { get; set; }
            public int BranchId { get; set; }
            public string? BranchName { get; set; }
            public decimal OldQuantity { get; set; }
            public decimal PurchaseQuantity { get; set; }
            public decimal SalesQuantity { get; set; }
            public decimal PurchaseReturnQuantity { get; set; }
            public decimal SalesReturnQuantity { get; set; }
            public decimal CorrectionQuantity { get; set; }
            public decimal CurrentStock { get; set; }
            public decimal Rate { get; set; }
        }

        public sealed class InwardReportResponse
        {
            public DateTime? FromDate { get; set; }
            public DateTime? ToDate { get; set; }
            public int? PartyId { get; set; }
            public int? ProductCategory { get; set; }
            public string? TagNo { get; set; }
            public int TotalHeaders { get; set; }
            public int TotalDetails { get; set; }
            public List<InwardReportHeaderDto> Headers { get; set; } = new();
        }

        public sealed class InwardReportHeaderDto
        {
            public long InwardId { get; set; }
            public int InwardNo { get; set; }
            public string? InwardFullNo { get; set; }
            public DateTime InwardDate { get; set; }
            public string? HeaderTagNo { get; set; }
            public int PartyId { get; set; }
            public string? PartyName { get; set; }
            public string? ReferenceNo { get; set; }
            public int? BranchId { get; set; }
            public int? FinanceYearId { get; set; }
            public string? Remarks { get; set; }
            public string? Status { get; set; }
            public bool IsActive { get; set; }
            public List<InwardReportDetailDto> Details { get; set; } = new();
        }

        public sealed class InwardReportDetailDto
        {
            public long DetailId { get; set; }
            public long HeaderId { get; set; }
            public string? TagNo { get; set; }
            public int ItemCategoryId { get; set; }
            public int ProductId { get; set; }
            public string? ProductCode { get; set; }
            public string ProductName { get; set; } = string.Empty;
            public int? ProductGroupId { get; set; }
            public string? ProductGroupName { get; set; }
            public string? Description { get; set; }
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
            public decimal? NetAmount { get; set; }
            public DateTime CreatedDate { get; set; }
        }

        public sealed class SalesReportResponse
        {
            public DateTime? FromDate { get; set; }
            public DateTime? ToDate { get; set; }
            public int? PartyId { get; set; }
            public int? ProductCategory { get; set; }
            public string? TagNo { get; set; }
            public int TotalHeaders { get; set; }
            public int TotalDetails { get; set; }
            public List<SalesReportHeaderDto> Headers { get; set; } = new();
        }

        public sealed class SalesReportHeaderDto
        {
            public long SalesId { get; set; }
            public int SalesNo { get; set; }
            public string? SalesFullNo { get; set; }
            public DateTime SalesDate { get; set; }
            public string? HeaderTagNo { get; set; }
            public int PartyId { get; set; }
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
            public string? Status { get; set; }
            public bool IsActive { get; set; }
            public List<SalesReportDetailDto> Details { get; set; } = new();
        }

        public sealed class SalesReportDetailDto
        {
            public long DetailId { get; set; }
            public long HeaderId { get; set; }
            public string? TagNo { get; set; }
            public int ItemCategoryId { get; set; }
            public int ProductId { get; set; }
            public string? ProductCode { get; set; }
            public string ProductName { get; set; } = string.Empty;
            public int? ProductGroupId { get; set; }
            public string? ProductGroupName { get; set; }
            public string? Description { get; set; }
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
            public decimal? NetAmount { get; set; }
            public DateTime CreatedDate { get; set; }
        }

        public sealed class TagwiseReportResponse
        {
            public DateTime? FromDate { get; set; }
            public DateTime? ToDate { get; set; }
            public int FinanceYearId { get; set; }
            public string? TagNo { get; set; }
            public int TotalRecords { get; set; }
            public List<TagwiseReportItem> Items { get; set; } = new();
        }

        public sealed class TagwiseReportItem
        {
            public DateTime Date { get; set; }
            public string? PartyName { get; set; }
            public int InwardNo { get; set; }
            public string? TagNo { get; set; }
            public string? CategoryName { get; set; }
            public string? ProductName { get; set; }
            public int PurityId { get; set; }
            public decimal? GrossWeight { get; set; }
            public decimal? WastageGrams { get; set; }
            public decimal? WastagePercentage { get; set; }
            public decimal? PurchaseValue { get; set; }
            public decimal? SalesValue { get; set; }
            public decimal? ProfitLossAmount { get; set; }
            public string ProfitLossDisplay { get; set; } = string.Empty;
            public string ProfitLossStatus { get; set; } = string.Empty;
        }
    }
}
