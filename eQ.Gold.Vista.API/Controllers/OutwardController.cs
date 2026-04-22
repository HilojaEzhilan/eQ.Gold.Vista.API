using System;
using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using eQ.Gold.Vista.API.Data;
using eQ.Gold.Vista.API.Entities;
using eQ.Gold.Vista.API.Services;

namespace eQ.Gold.Vista.API.Controllers
{
    public class OutwardController : BaseApiController
    {
        private readonly ILogger<OutwardController> _logger;
        private readonly IOutwardService _outwardService;
        private readonly GoldVistaDbContext _dbContext;

        public OutwardController(
            IOutwardService outwardService,
            GoldVistaDbContext dbContext,
            ILogger<OutwardController> logger)
        {
            _outwardService = outwardService;
            _dbContext = dbContext;
            _logger = logger;
        }

        [HttpPost("AddOutwardAsync")]
        public async Task<ActionResult> AddOutward([FromBody] OutwardHeader newOutwardHeader)
        {
            var userId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var uid) ? uid : 1;
            var result = await _outwardService.AddOutwardAsync(newOutwardHeader, userId);
            return Ok(result);
        }

        [HttpPost("AddGoldsmithReturn/{outwardId:long}")]
        public async Task<ActionResult> AddGoldsmithReturn(long outwardId, [FromBody] OutwardHeader model)
        {
            var userId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var uid) ? uid : 1;
            var result = await _outwardService.AddGoldsmithReturnAsync(outwardId, model, userId);
            return Ok(result);
        }

        [HttpGet("GetAllOutward")]
        public async Task<ActionResult> GetAllOutward()
        {
            var data = await _outwardService.GetAllOutwardAsync();
            return Ok(data);
        }

        [HttpGet("GetOutwardById/{id:long}")]
        public async Task<ActionResult> GetOutwardById(long id)
        {
            var data = await _outwardService.GetOutwardByIdAsync(id);
            if (data == null)
            {
                return NotFound();
            }

            return Ok(data);
        }

        [HttpGet("GetOutwardReturnSource/{outwardId:long}")]
        public async Task<ActionResult> GetOutwardReturnSource(long outwardId)
        {
            var data = await _outwardService.GetOutwardReturnSourceAsync(outwardId);
            if (data == null)
            {
                return NotFound();
            }

            return Ok(data);
        }

        [HttpPut("UpdateOutward/{id:long}")]
        public async Task<ActionResult> UpdateOutward(long id, [FromBody] OutwardHeader model)
        {
            var userId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var uid) ? uid : 1;
            var result = await _outwardService.UpdateOutwardAsync(id, model, userId);
            return Ok(result);
        }

        [HttpGet("GetAvailableInwardDetails")]
        public async Task<ActionResult> GetAvailableInwardDetails()
        {
            var data = await _outwardService.GetAvailableInwardDetailsAsync();
            return Ok(data);
        }

        [HttpGet("GetInwardDetailById/{iwdDetailId:long}")]
        public async Task<ActionResult> GetInwardDetailById(long iwdDetailId)
        {
            var data = await _outwardService.GetInwardDetailByIdAsync(iwdDetailId);
            if (data == null)
            {
                return NotFound();
            }

            return Ok(data);
        }

        [HttpGet("GetOutwardGetMaxCode")]
        public async Task<ActionResult> GetOutwardGetMaxCode([FromQuery] int financeYearId = 0, [FromQuery] int branchId = 0)
        {
            if (financeYearId > 0 && branchId > 0)
            {
                var outwardCode = await _outwardService.GenerateOutwardNoAsync(financeYearId, branchId, 0);

                var maxNoValue = await _dbContext.OutwardHeader
                    .OrderByDescending(x => x.owh_id)
                    .Select(x => x.owh_no)
                    .FirstOrDefaultAsync();

                return new JsonResult(new
                {
                    code = StatusCodes.Status200OK,
                    type = "Success",
                    owhCode = outwardCode,
                    owhNo = maxNoValue + 1
                });
            }

            long lastNo = 0;

            var maxNo = _dbContext.OutwardHeader
                .Select(fr => fr.owh_FullNo)
                .DefaultIfEmpty()
                .Max();

            if (!string.IsNullOrWhiteSpace(maxNo))
            {
                var numericPart = new string(maxNo.Where(char.IsDigit).ToArray());
                if (!string.IsNullOrWhiteSpace(numericPart))
                {
                    long.TryParse(numericPart, out lastNo);
                }
            }

            lastNo += 1;
            var legacyCode = "GVOW" + lastNo.ToString().PadLeft(6, '0');

            return new JsonResult(new
            {
                code = StatusCodes.Status200OK,
                type = "Success",
                owhCode = legacyCode,
                owhNo = lastNo
            });
        }

        [HttpGet("GetReturnMaxCode")]
        public async Task<ActionResult> GetReturnMaxCode([FromQuery] int financeYearId, [FromQuery] int branchId, [FromQuery] int itemTypeId)
        {
            if (financeYearId <= 0 || branchId <= 0 || itemTypeId <= 0)
            {
                return BadRequest("financeYearId, branchId and itemTypeId are required.");
            }

            var code = await _outwardService.GenerateReturnNoAsync(financeYearId, branchId, itemTypeId);
            var tagNo = await _outwardService.GenerateReturnTagNoAsync(financeYearId, branchId, itemTypeId);

            return new JsonResult(new
            {
                code = StatusCodes.Status200OK,
                type = "Success",
                owhCode = code,
                owdTagNo = tagNo
            });
        }
    }
}