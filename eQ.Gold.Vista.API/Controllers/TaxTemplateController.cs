using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using eQ.Gold.Vista.API.Entities;
using eQ.Gold.Vista.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace eQ.Gold.Vista.API.Controllers
{
    public class TaxTemplateController : BaseApiController
    {
        private readonly ILogger _logger;
        private readonly ITaxTemplateService _taxTemplateService;

        public TaxTemplateController(ITaxTemplateService taxTemplateService, ILoggerFactory loggerFactory)
        {
            _taxTemplateService = taxTemplateService;
            _logger = loggerFactory.CreateLogger(GetType());
        }

        private int GetLoggedInUserId()
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            return userIdClaim != null ? Convert.ToInt32(userIdClaim.Value) : 0;
        }

        [HttpPost("AddTaxTemplate")]
        public async Task<ActionResult> AddTaxTemplate([FromForm] TaxTemplate taxTemplate)
        {
            try
            {
                if (taxTemplate == null)
                {
                    return BadRequest(new ApiResponse { status = "Error", message = "Tax template data cannot be null", data = null });
                }

                int loggedInUserId = GetLoggedInUserId();
                var added = await _taxTemplateService.AddTaxTemplateAsync(taxTemplate, loggedInUserId);
                return Ok(new { success = "true", message = "Tax template inserted successfully", data = added });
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
                _logger.LogError(ex, "Error while adding tax template");
                return StatusCode(500, new ApiResponse { status = "Error", message = "An error occurred while processing your request.", data = null });
            }
        }

        [HttpGet("GetAllTaxTemplates")]
        public async Task<ActionResult> GetAllTaxTemplates()
        {
            try
            {
                var taxTemplates = await _taxTemplateService.GetAllTaxTemplatesAsync();
                return Ok(new { success = "true", message = "Tax templates found", data = taxTemplates });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching tax templates");
                return StatusCode(500, new ApiResponse { status = "Error", message = "An error occurred while processing your request.", data = null });
            }
        }

        [HttpGet("GetTaxTemplateById")]
        public async Task<ActionResult> GetTaxTemplateById(int taxTemplateId)
        {
            try
            {
                var taxTemplate = await _taxTemplateService.GetTaxTemplateByIdAsync(taxTemplateId);
                if (!taxTemplate.Any())
                {
                    return NotFound(new ApiResponse { status = "Error", message = $"Tax template with id {taxTemplateId} not found", data = null });
                }

                return Ok(new { success = "true", message = "Tax template found", data = taxTemplate });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching tax template by id");
                return StatusCode(500, new ApiResponse { status = "Error", message = "An error occurred while processing your request.", data = null });
            }
        }

        [HttpPost("UpdateTaxTemplate")]
        public async Task<ActionResult> UpdateTaxTemplate(int id, [FromForm] TaxTemplate taxTemplate)
        {
            try
            {
                if (taxTemplate == null)
                {
                    return BadRequest(new ApiResponse { status = "Error", message = "Tax template data cannot be null", data = null });
                }

                var existing = await _taxTemplateService.GetTaxTemplateByIdAsync(id);
                if (!existing.Any())
                {
                    return NotFound(new ApiResponse { status = "Error", message = $"Tax template with id {id} not found", data = null });
                }

                int loggedInUserId = GetLoggedInUserId();
                var updated = await _taxTemplateService.UpdateTaxTemplateAsync(id, taxTemplate, loggedInUserId);
                return Ok(new { success = "true", message = "Tax template updated successfully", data = updated });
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
                _logger.LogError(ex, "Error while updating tax template");
                return StatusCode(500, new ApiResponse { status = "Error", message = "An error occurred while processing your request.", data = null });
            }
        }
    }
}
