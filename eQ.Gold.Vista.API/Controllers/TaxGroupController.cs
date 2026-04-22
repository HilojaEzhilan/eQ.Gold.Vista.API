using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using eQ.Gold.Vista.API.Entities;
using eQ.Gold.Vista.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace eQ.Gold.Vista.API.Controllers
{
    public class TaxGroupController : BaseApiController
    {
        private readonly ILogger _logger;
        private readonly ITaxGroupService _taxGroupService;

        public TaxGroupController(ITaxGroupService taxGroupService, ILoggerFactory loggerFactory)
        {
            _taxGroupService = taxGroupService;
            _logger = loggerFactory.CreateLogger(GetType());
        }

        private int GetLoggedInUserId()
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            return userIdClaim != null ? Convert.ToInt32(userIdClaim.Value) : 0;
        }

        [HttpPost("AddTaxGroup")]
        public async Task<ActionResult> AddTaxGroup([FromForm] TaxGroup taxGroup)
        {
            try
            {
                if (taxGroup == null)
                {
                    return BadRequest(new ApiResponse { status = "Error", message = "Tax group data cannot be null", data = null });
                }

                int loggedInUserId = GetLoggedInUserId();
                var added = await _taxGroupService.AddTaxGroupAsync(taxGroup, loggedInUserId);
                return Ok(new { success = "true", message = "Tax group inserted successfully", data = added });
            }
            catch (ArgumentException ex) when (ex.Message.Contains("exists", StringComparison.OrdinalIgnoreCase))
            {
                return Conflict(new ApiResponse { status = "Error", message = ex.Message, data = null });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new ApiResponse { status = "Error", message = ex.Message, data = null });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while adding tax group");
                return StatusCode(500, new ApiResponse { status = "Error", message = "An error occurred while processing your request.", data = null });
            }
        }

        [HttpGet("GetAllTaxGroups")]
        public async Task<ActionResult> GetAllTaxGroups()
        {
            try
            {
                var taxGroups = await _taxGroupService.GetAllTaxGroupsAsync();
                return Ok(new { success = "true", message = "Tax groups found", data = taxGroups });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching tax groups");
                return StatusCode(500, new ApiResponse { status = "Error", message = "An error occurred while processing your request.", data = null });
            }
        }

        [HttpGet("GetTaxGroupById")]
        public async Task<ActionResult> GetTaxGroupById(int taxGroupId)
        {
            try
            {
                var taxGroup = await _taxGroupService.GetTaxGroupByIdAsync(taxGroupId);
                if (!taxGroup.Any())
                {
                    return NotFound(new ApiResponse { status = "Error", message = $"Tax group with id {taxGroupId} not found", data = null });
                }

                return Ok(new { success = "true", message = "Tax group found", data = taxGroup });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching tax group by id");
                return StatusCode(500, new ApiResponse { status = "Error", message = "An error occurred while processing your request.", data = null });
            }
        }

        [HttpPost("UpdateTaxGroup")]
        public async Task<ActionResult> UpdateTaxGroup(int id, [FromForm] TaxGroup taxGroup)
        {
            try
            {
                if (taxGroup == null)
                {
                    return BadRequest(new ApiResponse { status = "Error", message = "Tax group data cannot be null", data = null });
                }

                var existing = await _taxGroupService.GetTaxGroupByIdAsync(id);
                if (!existing.Any())
                {
                    return NotFound(new ApiResponse { status = "Error", message = $"Tax group with id {id} not found", data = null });
                }

                int loggedInUserId = GetLoggedInUserId();
                var updated = await _taxGroupService.UpdateTaxGroupAsync(id, taxGroup, loggedInUserId);
                return Ok(new { success = "true", message = "Tax group updated successfully", data = updated });
            }
            catch (ArgumentException ex) when (ex.Message.Contains("exists", StringComparison.OrdinalIgnoreCase))
            {
                return Conflict(new ApiResponse { status = "Error", message = ex.Message, data = null });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new ApiResponse { status = "Error", message = ex.Message, data = null });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating tax group");
                return StatusCode(500, new ApiResponse { status = "Error", message = "An error occurred while processing your request.", data = null });
            }
        }
    }
}
