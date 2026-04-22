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
    public class InwardController : BaseApiController
    {
        private readonly ILogger _logger;
        private readonly IInwardService _inwardService;
        private readonly GoldVistaDbContext _dbContext;

        public InwardController(
            IInwardService inwardService,
            GoldVistaDbContext dbContext,
            ILoggerFactory loggerFactory)
        {
            _inwardService = inwardService;
            _dbContext = dbContext;
            _logger = loggerFactory.CreateLogger(GetType());
        }



        [HttpPost("AddInwardAsync")]
        public async Task<ActionResult> AddInward([FromBody] InwardHeader newInwardHeader)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "1";

            var result = await _inwardService.AddInwardAsync(newInwardHeader, userId);

            return Ok(result);
        }

        [HttpGet("GetAllInward")]
        public async Task<ActionResult> GetAllInward()
        {
            var data = await _inwardService.GetAllInwardAsync();
            return Ok(data);
        }

        [HttpGet("GetAllInwardFullNo")]
        public async Task<ActionResult> GetAllInwardFullNo()
        {
            var data = await _inwardService.GetAvailableInwardFullnoAsync();
            return Ok(data);
        }

        [HttpGet("GetAllInwardDetailSerialCode")]
        public async Task<ActionResult> GetAllInwardDetailSerialCode()
        {
            var data = await _inwardService.GetAvailableInwardDetailsFullnoAsync();
            return Ok(data);
        }

        [HttpGet("GetAllInwardDetailSerialCodeAll")]
        public async Task<ActionResult> GetAllInwardDetailSerialCodeAll()
        {
            var data = await _inwardService.GetAvailableInwardDetailsFullnoALLAsync();
            return Ok(data);
        }

        [HttpGet("GetInwardById/{id}")]
        public async Task<ActionResult> GetInwardById(int id)
        {
            var data = await _inwardService.GetInwardByIdAsync(id);
            return Ok(data);
        }

        [HttpGet("GetInwardByIdsalesDeatils/{id}")]
        public async Task<ActionResult> GetInwardByIdsalesDeatils(int id)
        {
            var data = await _inwardService.GetInwardByIdDetailsforsalesAsync(id);
            return Ok(data);
        }

        [HttpGet("GetInwardByIdsalesOnlyDeatils/{id}")]
        public async Task<ActionResult> GetInwardByIdsalesOnlyDeatils(int id)
        {
            var data = await _inwardService.GetInwardByIdOnlyDetailsforsalesAsync(id);
            return Ok(data);
        }

        [HttpGet("GetInwardByIdOnlyDetailsforsalesALL")]
        public async Task<ActionResult> GetInwardByIdOnlyDetailsforsalesALL()
        {
            var data = await _inwardService.GetInwardByIdOnlyDetailsforsalesALLSAsync();
            return Ok(data);
        }

        [HttpPut("UpdateInward/{id}")]
        public async Task<ActionResult> UpdateInward(int id, [FromBody] InwardHeader model)
         {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "1";

            var result = await _inwardService.UpdateInwardAsync(id, model, userId);

            return Ok(result);
        }

        [HttpGet("GetInwardGetMaxCode")]
        public async Task<ActionResult<IEnumerable<Product>>> GetInwardGetMaxCode()
        {
            int lastNo = 0;
            string inwardCode = string.Empty;

            lastNo = Convert.ToInt32(_dbContext.InwardHeader.Select(fr => fr.IwhNo).DefaultIfEmpty().Max());
            lastNo = lastNo + 1;
            inwardCode = "GVIW" + (lastNo.ToString().PadLeft(6, '0'));
            string code = inwardCode;
            if (code == string.Empty)
            {
                return new JsonResult(new { code = StatusCodes.Status200OK, type = "Failed", iwhCode = code });
            }
            return new JsonResult(new { code = StatusCodes.Status200OK, type = "Success", iwhCode = code });
            
        }

        [HttpGet("GetInwardDetailWiseGetMaxCode")]
        public async Task<IActionResult> GetInwardDetailWiseGetMaxCode(int productid, int branchId = 1, int financeId = 1)
        {
            try
            {
                var financeCode = await _dbContext.FinanceYear
                    .Where(fr => fr.FyId == financeId)
                    .Select(fr => fr.fyShortCode)
                    .FirstOrDefaultAsync();

                var branchCode = await _dbContext.branches
                    .Where(br => br.BrnId == branchId)
                    .Select(br => br.BrnCode)
                    .FirstOrDefaultAsync();

                var productCode = await _dbContext.Products
                    .Where(pr => pr.ProductId == productid)
                    .Select(pr => pr.ProductCode)
                    .FirstOrDefaultAsync();

                if (string.IsNullOrWhiteSpace(financeCode) ||
                    string.IsNullOrWhiteSpace(branchCode) ||
                    string.IsNullOrWhiteSpace(productCode))
                {
                    return new JsonResult(new
                    {
                        code = StatusCodes.Status400BadRequest,
                        type = "Failed",
                        message = "Invalid finance year, branch, or product.",
                        iwdSerialno = string.Empty,
                        serialDetailNo = 0,
                        financeCode = string.Empty,
                        branchCode = string.Empty,
                        productCode = string.Empty
                    });
                }

                var lastNo = await _dbContext.InwardDetail
                    .Where(x => x.iwdFinanceYearId == financeId && x.IwdItemTypeId == productid)
                    .Select(x => (int?)x.iwdSerialDetailNo)
                    .MaxAsync() ?? 0;

                lastNo += 1;

                var inwardCode = $"{branchCode}{financeCode}{productCode}{lastNo.ToString().PadLeft(6, '0')}";

                return new JsonResult(new
                {
                    code = StatusCodes.Status200OK,
                    type = "Success",
                    iwdSerialno = inwardCode,
                    serialDetailNo = lastNo,
                    financeCode,
                    branchCode,
                    productCode
                });
            }
            catch (Exception ex)
            {
                return new JsonResult(new
                {
                    code = StatusCodes.Status500InternalServerError,
                    type = "Failed",
                    message = ex.Message,
                    iwdSerialno = string.Empty,
                    serialDetailNo = 0,
                    financeCode = string.Empty,
                    branchCode = string.Empty,
                    productCode = string.Empty
                });
            }
        }
        [HttpGet("GetInwardReport")]
        public async Task<ActionResult> GetInwardReport([FromQuery] long iwh_id, [FromQuery] int financeYearId)
        {
            if (iwh_id <= 0 || financeYearId <= 0)
            {
                return BadRequest(new
                {
                    success = "false",
                    message = "iwh_id and financeYearId are required and must be greater than zero.",
                    data = (object?)null
                });
            }

            var reportRows = await
                (from header in _dbContext.InwardHeader.AsNoTracking()
                 join detail in _dbContext.InwardDetail.AsNoTracking() on header.IwhId equals detail.IwdHeaderId
                 join partyJoin in _dbContext.Parties.AsNoTracking() on header.IwhPartyId equals (long)partyJoin.PartyId into partyLeft
                 from party in partyLeft.DefaultIfEmpty()
                 join branchJoin in _dbContext.branches.AsNoTracking() on header.IwhBranchId equals (int?)branchJoin.BrnId into branchLeft
                 from branch in branchLeft.DefaultIfEmpty()
                 join product in _dbContext.Products.AsNoTracking() on detail.IwdItemTypeId equals product.ProductId
                 join groupJoin in _dbContext.ProductGroups.AsNoTracking() on product.ProductGroupId equals (int?)groupJoin.ProductGroupId into groupLeft
                 from productGroup in groupLeft.DefaultIfEmpty()
                 where header.IwhId == iwh_id && header.iwhFinanceYearId == financeYearId
                 orderby detail.IwdDetailId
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
                     header.IwhCreatedBy,
                     header.IwhCreatedDate,
                     header.IwhModifiedBy,
                     header.IwhModifiedDate,
                     PartyName = party != null ? party.PartyName : null,
                     PartyCode = party != null ? party.PartyCode : null,
                     PartyPhone = party != null ? party.PartyPhone : null,
                     PartyMobile = party != null ? party.PartyMobile : null,
                     PartyEmail = party != null ? party.PartyEmail : null,
                     PartyTin = party != null ? party.PartyTin : null,
                     PartyCst = party != null ? party.PartyCst : null,
                     PartyPan = party != null ? party.PartyPan : null,
                     PartyGstNo = party != null ? party.PartyGstNo : null,
                     PartyAddress1 = party != null
                        ? _dbContext.PartyContactDetails.AsNoTracking()
                            .Where(c => c.PartyId == party.PartyId)
                            .OrderByDescending(c => c.IsDefault == true)
                            .ThenBy(c => c.PartyContactDetailId)
                            .Select(c => c.Address1)
                            .FirstOrDefault()
                        : null,
                     PartyAddress2 = party != null
                        ? _dbContext.PartyContactDetails.AsNoTracking()
                            .Where(c => c.PartyId == party.PartyId)
                            .OrderByDescending(c => c.IsDefault == true)
                            .ThenBy(c => c.PartyContactDetailId)
                            .Select(c => c.Address2)
                            .FirstOrDefault()
                        : null,
                     PartyAddress3 = party != null
                        ? _dbContext.PartyContactDetails.AsNoTracking()
                            .Where(c => c.PartyId == party.PartyId)
                            .OrderByDescending(c => c.IsDefault == true)
                            .ThenBy(c => c.PartyContactDetailId)
                            .Select(c => c.Address3)
                            .FirstOrDefault()
                        : null,
                     PartyCity = party != null
                        ? _dbContext.PartyContactDetails.AsNoTracking()
                            .Where(c => c.PartyId == party.PartyId)
                            .OrderByDescending(c => c.IsDefault == true)
                            .ThenBy(c => c.PartyContactDetailId)
                            .Select(c => c.City)
                            .FirstOrDefault()
                        : null,
                     PartyState = party != null
                        ? _dbContext.PartyContactDetails.AsNoTracking()
                            .Where(c => c.PartyId == party.PartyId)
                            .OrderByDescending(c => c.IsDefault == true)
                            .ThenBy(c => c.PartyContactDetailId)
                            .Select(c => c.State)
                            .FirstOrDefault()
                        : null,
                     PartyZipCode = party != null
                        ? _dbContext.PartyContactDetails.AsNoTracking()
                            .Where(c => c.PartyId == party.PartyId)
                            .OrderByDescending(c => c.IsDefault == true)
                            .ThenBy(c => c.PartyContactDetailId)
                            .Select(c => c.ZipCode)
                            .FirstOrDefault()
                        : null,
                     PartyContactPerson = party != null
                        ? _dbContext.PartyContactDetails.AsNoTracking()
                            .Where(c => c.PartyId == party.PartyId)
                            .OrderByDescending(c => c.IsDefault == true)
                            .ThenBy(c => c.PartyContactDetailId)
                            .Select(c => c.ContactPerson)
                            .FirstOrDefault()
                        : null,
                     PartyContactPersonPhoneNo = party != null
                        ? _dbContext.PartyContactDetails.AsNoTracking()
                            .Where(c => c.PartyId == party.PartyId)
                            .OrderByDescending(c => c.IsDefault == true)
                            .ThenBy(c => c.PartyContactDetailId)
                            .Select(c => c.ContactPersonPhoneNo)
                            .FirstOrDefault()
                        : null,
                     BranchName = branch != null ? branch.BrnName : null,
                     BranchCode = branch != null ? branch.BrnCode : null,
                     BranchStallName = branch != null ? branch.BrnStallName : null,
                     BranchContactNo = branch != null ? branch.BrnContactNo : null,
                     BranchGstNo = branch != null ? branch.BrnGstNo : null,
                     BranchPanNo = branch != null ? branch.BrnPanNo : null,
                     BranchIsDefault = branch != null ? branch.BrnIsDefault : null,
                     BranchIsActive = branch != null ? branch.BrnIsActive : null,
                     BranchIsGstBill = branch != null ? branch.BrnIsGstBill : null,
                     DetailId = detail.IwdDetailId,
                     detail.IwdSerialNo,
                     detail.IwdItemCategoryId,
                     detail.IwdItemTypeId,
                     detail.IwdPurityId,
                     detail.IwdPurityPercent,
                     detail.IwdIsOldGold,
                     detail.IwdDescription,
                     detail.iwdGramns,
                     detail.iwdGramsValue,
                     detail.siWastagePercentage,
                     detail.iwdWastageGrams,
                     detail.iwdMakingPercenatage,
                     detail.iwdMakingCharges,
                     detail.iwdGstPercentage,
                     detail.iwdGstValue,
                     detail.iwdNetAmount,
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
                     detail.IwdImagePath,
                     detail.iwdFinanceYearId,
                     detail.IwdCreatedBy,
                     detail.IwdCreatedDate,
                     detail.IwdModifiedBy,
                     detail.IwdModifiedDate,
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
                    message = $"No inward report found for iwh_id {iwh_id} and financeYearId {financeYearId}.",
                    data = (object?)null
                });
            }

            var first = reportRows[0];
            var response = new InwardReportDto
            {
                InwardId = first.HeaderId,
                InwardNo = first.IwhNo,
                InwardFullNo = first.iwhFullNo,
                InwardDate = first.IwhDate,
                HeaderTagNo = first.IwhTagNo,
                PartyId = first.IwhPartyId,
                PartyName = first.PartyName,
                PartyDetails = new PartyReportInfoDto
                {
                    PartyId = (int?)first.IwhPartyId,
                    PartyCode = first.PartyCode,
                    PartyName = first.PartyName,
                    Phone = first.PartyPhone,
                    Mobile = first.PartyMobile,
                    Email = first.PartyEmail,
                    Tin = first.PartyTin,
                    Cst = first.PartyCst,
                    Pan = first.PartyPan,
                    GstNo = first.PartyGstNo,
                    Address1 = first.PartyAddress1,
                    Address2 = first.PartyAddress2,
                    Address3 = first.PartyAddress3,
                    City = first.PartyCity,
                    State = first.PartyState,
                    ZipCode = first.PartyZipCode,
                    ContactPerson = first.PartyContactPerson,
                    ContactPersonPhoneNo = first.PartyContactPersonPhoneNo
                },
                ReferenceNo = first.IwhReferenceNo,
                BranchId = first.IwhBranchId,
                BranchDetails = new BranchReportInfoDto
                {
                    BranchId = first.IwhBranchId,
                    BranchName = first.BranchName,
                    BranchCode = first.BranchCode,
                    StallName = first.BranchStallName,
                    ContactNo = first.BranchContactNo,
                    GstNo = first.BranchGstNo,
                    PanNo = first.BranchPanNo,
                    IsDefault = first.BranchIsDefault,
                    IsActive = first.BranchIsActive,
                    IsGstBill = first.BranchIsGstBill
                },
                FinanceYearId = first.iwhFinanceYearId,
                Remarks = first.IwhRemarks,
                Status = first.IwhStatus,
                IsActive = first.IwhIsActive,
                CreatedBy = first.IwhCreatedBy,
                CreatedDate = first.IwhCreatedDate,
                ModifiedBy = first.IwhModifiedBy,
                ModifiedDate = first.IwhModifiedDate,
                Details = reportRows.Select(d => new InwardReportDetailDto
                {
                    DetailId = d.DetailId,
                    TagNo = d.IwdSerialNo,
                    ItemCategoryId = d.IwdItemCategoryId,
                    ProductId = d.IwdItemTypeId,
                    ProductCode = d.ProductCode,
                    ProductName = d.ProductName,
                    ProductGroupId = d.ProductGroupId,
                    ProductGroupName = d.ProductGroupName,
                    PurityId = d.IwdPurityId,
                    PurityPercent = d.IwdPurityPercent,
                    IsOldGold = d.IwdIsOldGold,
                    Description = d.IwdDescription,
                    Grams = d.iwdGramns,
                    GramsValue = d.iwdGramsValue,
                    WastagePercentage = d.siWastagePercentage,
                    WastageGrams = d.iwdWastageGrams,
                    MakingPercentage = d.iwdMakingPercenatage,
                    MakingCharges = d.iwdMakingCharges,
                    GstPercentage = d.iwdGstPercentage,
                    GstValue = d.iwdGstValue,
                    NetAmount = d.iwdNetAmount,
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
                    ImagePath = d.IwdImagePath,
                    DetailFinanceYearId = d.iwdFinanceYearId,
                    CreatedBy = d.IwdCreatedBy,
                    CreatedDate = d.IwdCreatedDate,
                    ModifiedBy = d.IwdModifiedBy,
                    ModifiedDate = d.IwdModifiedDate
                }).ToList()
            };

            return Ok(new
            {
                success = "true",
                message = "Inward report fetched successfully.",
                data = response
            });
        }

    }
}
