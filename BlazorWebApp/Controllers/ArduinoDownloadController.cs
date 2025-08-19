using Microsoft.AspNetCore.Mvc;
using System.IO;

namespace BlazorWebApp.Controllers
{
[ApiController]
[Route("arduino-download")]
public class ArduinoDownloadController : ControllerBase
{
    // Download für generierte Dateien aus /config/arduino
    [HttpGet("{fileName}")]
    public IActionResult Download(string fileName)
    {
        var path = Path.Combine("/config/arduino", fileName);

        if (!System.IO.File.Exists(path))
            return NotFound();

        var contentType = "application/octet-stream";
        var fileBytes = System.IO.File.ReadAllBytes(path);
        return File(fileBytes, contentType, fileName);
    }

    // Download für statische Dateien aus wwwroot/arduino
    [HttpGet("static/{fileName}")]
    public IActionResult DownloadStatic(string fileName)
    {
        var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "arduino", fileName);

        if (!System.IO.File.Exists(path))
            return NotFound();

        var contentType = "application/octet-stream";
        var fileBytes = System.IO.File.ReadAllBytes(path);
        return File(fileBytes, contentType, fileName);
    }
}
}