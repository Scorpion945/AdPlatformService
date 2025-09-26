using AdPlatformService.Models;
using Microsoft.AspNetCore.Mvc;
using AdPlatformService.Services;

namespace AdPlatformService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AdPlatformController : ControllerBase
{
    private readonly Services.AdPlatformService _adPlatformService;

    public AdPlatformController(Services.AdPlatformService adPlatformService)
    {
        _adPlatformService = adPlatformService;
    }

    [HttpPost("upload")]
    public IActionResult UploadData([FromBody] List<AdPlatform> platforms)
    {
        try
        {
            _adPlatformService.LoadData(platforms);
            return Ok("Данные успешно загружены");
        }
        catch (Exception ex)
        {
            return BadRequest($"Ошибка загрузки данных: {ex.Message}");
        }
    }

    [HttpGet("search")]
    public IActionResult SearchPlatforms([FromQuery] string location)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(location))
            {
                return BadRequest("Локация не указана");
            }

            var platforms = _adPlatformService.FindPlatforms(location);
            return Ok(platforms);
        }
        catch (Exception ex)
        {

            return StatusCode(500, $"Внутренняя ошибка сервера: {ex.Message}");
        }
        
    }
}