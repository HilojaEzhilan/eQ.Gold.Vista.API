using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using eQ.Gold.Vista.API.Entities;
using eQ.Gold.Vista.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace eQ.Gold.Vista.API.Controllers
{
    [ApiController]

    public class MeasurementController : BaseApiController
    {
        private readonly ILogger _logger;
        private readonly IMeasurementService _measurementService;

        public MeasurementController(
            IMeasurementService measurementService,
            ILoggerFactory loggerFactory)
        {
            _measurementService = measurementService;
            _logger = loggerFactory.CreateLogger(GetType());
        }

        private int GetLoggedInUserId()
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            return userIdClaim != null ? Convert.ToInt32(userIdClaim.Value) : 0;
        }

        [HttpPost("AddMeasurement")]
        public async Task<ActionResult> AddMeasurement([FromForm] Measurement measurement)
        {
            try
            {
                if (measurement == null)
                {
                    return BadRequest(new ApiResponse { status = "Error", message = "Measurement data cannot be null", data = null });
                }

                int loggedInUserId = GetLoggedInUserId();
                var added = await _measurementService.AddMeasurementAsync(measurement, loggedInUserId);

                return Ok(new { success = "true", message = "Measurement inserted successfully", data = added });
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
                _logger.LogError(ex, "Error while adding measurement");
                return StatusCode(500, new ApiResponse { status = "Error", message = "An error occurred while processing your request.", data = null });
            }
        }

        [HttpGet("GetAllMeasurements")]
        public async Task<ActionResult> GetAllMeasurements()
        {
            try
            {
                var measurements = await _measurementService.GetAllMeasurementsAsync();
                return Ok(new { success = "true", message = "Measurements found", data = measurements });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching measurements");
                return StatusCode(500, new ApiResponse { status = "Error", message = "An error occurred while processing your request.", data = null });
            }
        }

        [HttpGet("GetMeasurementById")]
        public async Task<ActionResult> GetMeasurementById(int measurementId)
        {
            try
            {
                var measurement = await _measurementService.GetMeasurementByIdAsync(measurementId);
                if (!measurement.Any())
                {
                    return NotFound(new ApiResponse { status = "Error", message = $"Measurement with id {measurementId} not found", data = null });
                }

                return Ok(new { success = "true", message = "Measurement found", data = measurement });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching measurement by id");
                return StatusCode(500, new ApiResponse { status = "Error", message = "An error occurred while processing your request.", data = null });
            }
        }

        [HttpPost("UpdateMeasurement")]
        public async Task<ActionResult> UpdateMeasurement(int id, [FromForm] Measurement measurement)
        {
            try
            {
                if (measurement == null)
                {
                    return BadRequest(new ApiResponse { status = "Error", message = "Measurement data cannot be null", data = null });
                }

                var existing = await _measurementService.GetMeasurementByIdAsync(id);
                if (!existing.Any())
                {
                    return NotFound(new ApiResponse { status = "Error", message = $"Measurement with id {id} not found", data = null });
                }

                int loggedInUserId = GetLoggedInUserId();
                var updated = await _measurementService.UpdateMeasurementAsync(id, measurement, loggedInUserId);

                return Ok(new { success = "true", message = "Measurement updated successfully", data = updated });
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
                _logger.LogError(ex, "Error while updating measurement");
                return StatusCode(500, new ApiResponse { status = "Error", message = "An error occurred while processing your request.", data = null });
            }
        }
    }
}
