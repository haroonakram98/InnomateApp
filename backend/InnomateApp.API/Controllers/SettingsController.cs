using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using InnomateApp.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InnomateApp.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class SettingsController : ControllerBase
    {
        private readonly ISettingService _settingService;

        public SettingsController(ISettingService settingService)
        {
            _settingService = settingService;
        }

        [HttpGet]
        public async Task<IActionResult> GetSettings()
        {
            try
            {
                var settings = await _settingService.GetSettingsAsync();
                return Ok(settings);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveSettings([FromBody] Dictionary<string, string> settings)
        {
            if (settings == null)
            {
                return BadRequest(new { message = "Settings data is required" });
            }

            try
            {
                await _settingService.SaveSettingsAsync(settings);
                return Ok(new { message = "Settings saved successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet("tenant/{tenantId}")]
        public async Task<IActionResult> GetTenantSettings(int tenantId)
        {
            try
            {
                var settings = await _settingService.GetTenantSettingsAsync(tenantId);
                return Ok(settings);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPost("tenant/{tenantId}")]
        public async Task<IActionResult> SaveTenantSettings(int tenantId, [FromBody] Dictionary<string, string> settings)
        {
            if (settings == null)
            {
                return BadRequest(new { message = "Settings data is required" });
            }

            try
            {
                await _settingService.SaveTenantSettingsAsync(tenantId, settings);
                return Ok(new { message = "Tenant settings saved successfully" });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}
