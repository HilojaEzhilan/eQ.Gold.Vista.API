using System;
using System.IO;
using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using eQ.Gold.Vista.API.Entities;
using eQ.Gold.Vista.API.Services;
using eQ.Gold.Vista.API.Data;

namespace eQ.Gold.Vista.API.Controllers
{
    public class salesController : BaseApiController
    { 
        private readonly ILogger _logger;
        private readonly ISalesService _salesService;
        private readonly GoldVistaDbContext _dbContext;

        public salesController(
            ISalesService salesService,
            GoldVistaDbContext dbContext,
            ILoggerFactory loggerFactory)
        {
            _salesService = salesService;
            _dbContext = dbContext;
            _logger = loggerFactory.CreateLogger(GetType());
        }



        [HttpPost("AddSalesAsync")]
        public async Task<ActionResult> AddSales([FromBody] salesHeader newsalesHeader)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "1";

            var result = await _salesService.AddsalesAsync(newsalesHeader, userId);

            return Ok(result);
        }

        [HttpGet("GetAllsales")]
        public async Task<ActionResult> GetAllsales()
        {
            var data = await _salesService.GetAllsalesAsync();
            return Ok(data);
        }

        [HttpGet("GetsalesById/{id}")]
        public async Task<ActionResult> GetSalesById(int id)
        {
            var data = await _salesService.GetsalesByIdAsync(id);
            return Ok(data);
        }

        [HttpGet("GetSalesReport")]
        public async Task<ActionResult> GetSalesReport([FromQuery] long sih_id, [FromQuery] int sih_FinanceYearId)
        {
            if (sih_id <= 0 || sih_FinanceYearId <= 0)
            {
                return BadRequest(new
                {
                    success = "false",
                    message = "sih_id and sih_FinanceYearId are required and must be greater than zero.",
                    data = (object?)null
                });
            }

            var reportRows = await
                (from header in _dbContext.salesHeader.AsNoTracking()
                 join detail in _dbContext.salesDetail.AsNoTracking() on header.sihId equals detail.sidHeaderId
                 join partyJoin in _dbContext.Parties.AsNoTracking() on header.sihPartyId equals (long)partyJoin.PartyId into partyLeft
                 from party in partyLeft.DefaultIfEmpty()
                 join product in _dbContext.Products.AsNoTracking() on detail.sidItemTypeId equals product.ProductId
                 join groupJoin in _dbContext.ProductGroups.AsNoTracking() on product.ProductGroupId equals (int?)groupJoin.ProductGroupId into groupLeft
                 from productGroup in groupLeft.DefaultIfEmpty()
                 where header.sihId == sih_id && header.sihFinanceYearId == sih_FinanceYearId
                 orderby detail.sidDetailId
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
                     header.sihCreatedBy,
                     header.sihCreatedDate,
                     header.sihModifiedBy,
                     header.sihModifiedDate,
                     PartyName = party != null ? party.PartyName : null,
                     DetailId = detail.sidDetailId,
                     detail.sidSerialNo,
                     detail.sidItemCategoryId,
                     detail.sidItemTypeId,
                     detail.sidPurityId,
                     detail.sidPurityPercent,
                     detail.sidIsOldGold,
                     detail.sidDescription,
                     detail.sidGramns,
                     detail.sidGramsValue,
                     detail.siWastagePercentage,
                     detail.sidWastageGrams,
                     detail.sidMakingPercenatage,
                     detail.sidMakingCharges,
                     detail.sidGstPercentage,
                     detail.sidGstValue,
                     detail.sidNetAmount,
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
                     detail.sidImagePath,
                     detail.sidFinanceYearId,
                     detail.sidCreatedBy,
                     detail.sidCreatedDate,
                     detail.sidModifiedBy,
                     detail.sidModifiedDate,
                     ProductName = product.ProductName,
                     ProductCode = product.ProductCode,
                     ProductGroupId = product.ProductGroupId,
                     ProductGroupName = productGroup != null ? productGroup.ProductGroupName : null
                 }).ToListAsync();

            if (!reportRows.Any())
            {
                return NotFound(new
                {
                    success = "false",
                    message = $"No sales report found for sih_id {sih_id} and sih_FinanceYearId {sih_FinanceYearId}.",
                    data = (object?)null
                });
            }

            var first = reportRows[0];
            var response = new SalesReportDto
            {
                SalesId = first.HeaderId,
                SalesNo = first.sihNo,
                SalesFullNo = first.sihFullNo,
                SalesDate = first.sihDate,
                HeaderTagNo = first.sihTagNo,
                PartyId = first.sihPartyId,
                PartyName = first.PartyName,
                InwardId = first.sihInwardId,
                ReferenceNo = first.sihReferenceNo,
                BranchId = first.sihBranchId,
                FinanceYearId = first.sihFinanceYearId,
                Remarks = first.sihRemarks,
                BillingAddress = first.sihBillingAddress,
                ShippingAddress = first.sihShippingAddress,
                GstNo = first.sihGstNo,
                PanNo = first.sihPanNo,
                PhoneNo = first.sihPhoneNo,
                Status = first.sihStatus,
                IsActive = first.sihIsActive,
                CreatedBy = first.sihCreatedBy,
                CreatedDate = first.sihCreatedDate,
                ModifiedBy = first.sihModifiedBy,
                ModifiedDate = first.sihModifiedDate,
                Details = reportRows.Select(d => new SalesReportDetailDto
                {
                    DetailId = d.DetailId,
                    TagNo = d.sidSerialNo,
                    ItemCategoryId = d.sidItemCategoryId,
                    ProductId = d.sidItemTypeId,
                    ProductCode = d.ProductCode,
                    ProductName = d.ProductName,
                    ProductGroupId = d.ProductGroupId,
                    ProductGroupName = d.ProductGroupName,
                    PurityId = d.sidPurityId,
                    PurityPercent = d.sidPurityPercent,
                    IsOldGold = d.sidIsOldGold,
                    Description = d.sidDescription,
                    Grams = d.sidGramns,
                    GramsValue = d.sidGramsValue,
                    WastagePercentage = d.siWastagePercentage,
                    WastageGrams = d.sidWastageGrams,
                    MakingPercentage = d.sidMakingPercenatage,
                    MakingCharges = d.sidMakingCharges,
                    GstPercentage = d.sidGstPercentage,
                    GstValue = d.sidGstValue,
                    NetAmount = d.sidNetAmount,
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
                    ImagePath = d.sidImagePath,
                    DetailFinanceYearId = d.sidFinanceYearId,
                    CreatedBy = d.sidCreatedBy,
                    CreatedDate = d.sidCreatedDate,
                    ModifiedBy = d.sidModifiedBy,
                    ModifiedDate = d.sidModifiedDate
                }).ToList()
            };

            return Ok(new
            {
                success = "true",
                message = "Sales report fetched successfully.",
                data = response
            });
        }

        [HttpPut("Updatesales/{id}")]
        public async Task<ActionResult> UpdateSales(int id, [FromBody] salesHeader model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "1";

            var result = await _salesService.UpdatesalesAsync(id, model, userId);

            return Ok(result);
        }

        [HttpGet("GetsalesGetMaxCode")]
        public async Task<ActionResult<IEnumerable<Product>>> GetSalesGetMaxCode()
        {
            int lastNo = 0;
            string salesCode = string.Empty;

            lastNo = Convert.ToInt32(_dbContext.salesHeader.Select(fr => fr.sihNo).DefaultIfEmpty().Max());
            lastNo = lastNo + 1;
            salesCode = "GVSD" + (lastNo.ToString().PadLeft(6, '0'));
            string code = salesCode;
            if (code == string.Empty)
            {
                return new JsonResult(new { code = StatusCodes.Status200OK, type = "Failed", iwhCode = code });
            }
            return new JsonResult(new { code = StatusCodes.Status200OK, type = "Success", iwhCode = code });
            
        }

    }

}
