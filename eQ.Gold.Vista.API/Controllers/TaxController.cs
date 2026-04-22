using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using eQ.Gold.Vista.API.Entities;
using eQ.Gold.Vista.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace eQ.Gold.Vista.API.Controllers
{
    public class TaxController : BaseApiController
    {
        private readonly ILogger _logger;
        private readonly ITaxService _taxService;

        public TaxController(ITaxService taxService, ILoggerFactory loggerFactory)
        {
            _taxService = taxService;
            _logger = loggerFactory.CreateLogger(GetType());
        }

        private int GetLoggedInUserId()
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            return userIdClaim != null ? Convert.ToInt32(userIdClaim.Value) : 0;
        }

        [HttpPost("AddTax")]
        public async Task<ActionResult> AddTax([FromForm] Tax tax)
        {
            try
            {
                if (tax == null)
                {
                    return BadRequest(new ApiResponse { status = "Error", message = "Tax data cannot be null", data = null });
                }

                int loggedInUserId = GetLoggedInUserId();
                var added = await _taxService.AddTaxAsync(tax, loggedInUserId);
                return Ok(new { success = "true", message = "Tax inserted successfully", data = added });
            }
            catch (ArgumentException ex) when (ex.Message.Contains("exists", StringComparison.OrdinalIgnoreCase))
            {
                return Conflict(new ApiResponse { status = "Error", message = ex.Message, data = null });
            }
            catch (ArgumentException ex) when (ex.Message.Contains("not found", StringComparison.OrdinalIgnoreCase))
            {
                return NotFound(new ApiResponse { status = "Error", message = ex.Message, data = null });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new ApiResponse { status = "Error", message = ex.Message, data = null });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while adding tax");
                return StatusCode(500, new ApiResponse { status = "Error", message = "An error occurred while processing your request.", data = null });
            }
        }

        [HttpGet("GetAllTaxes")]
        public async Task<ActionResult> GetAllTaxes()
        {
            try
            {
                var taxes = await _taxService.GetAllTaxesAsync();
                return Ok(new { success = "true", message = "Taxes found", data = taxes });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching taxes");
                return StatusCode(500, new ApiResponse { status = "Error", message = "An error occurred while processing your request.", data = null });
            }
        }

        [HttpGet("GetTaxById")]
        public async Task<ActionResult> GetTaxById(int taxId)
        {
            try
            {
                var tax = await _taxService.GetTaxByIdAsync(taxId);
                if (!tax.Any())
                {
                    return NotFound(new ApiResponse { status = "Error", message = $"Tax with id {taxId} not found", data = null });
                }

                return Ok(new { success = "true", message = "Tax found", data = tax });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching tax by id");
                return StatusCode(500, new ApiResponse { status = "Error", message = "An error occurred while processing your request.", data = null });
            }
        }

        [HttpPost("UpdateTax")]
        public async Task<ActionResult> UpdateTax(int id, [FromForm] Tax tax)
        {
            try
            {
                if (tax == null)
                {
                    return BadRequest(new ApiResponse { status = "Error", message = "Tax data cannot be null", data = null });
                }

                var existing = await _taxService.GetTaxByIdAsync(id);
                if (!existing.Any())
                {
                    return NotFound(new ApiResponse { status = "Error", message = $"Tax with id {id} not found", data = null });
                }

                int loggedInUserId = GetLoggedInUserId();
                var updated = await _taxService.UpdateTaxAsync(id, tax, loggedInUserId);
                return Ok(new { success = "true", message = "Tax updated successfully", data = updated });
            }
            catch (ArgumentException ex) when (ex.Message.Contains("exists", StringComparison.OrdinalIgnoreCase))
            {
                return Conflict(new ApiResponse { status = "Error", message = ex.Message, data = null });
            }
            catch (ArgumentException ex) when (ex.Message.Contains("not found", StringComparison.OrdinalIgnoreCase))
            {
                return NotFound(new ApiResponse { status = "Error", message = ex.Message, data = null });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new ApiResponse { status = "Error", message = ex.Message, data = null });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating tax");
                return StatusCode(500, new ApiResponse { status = "Error", message = "An error occurred while processing your request.", data = null });
            }
        }
    }
}
