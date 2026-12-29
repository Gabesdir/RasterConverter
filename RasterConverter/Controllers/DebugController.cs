using System.ComponentModel.DataAnnotations;
using System.IO.Compression;
using Microsoft.AspNetCore.Mvc;
using RasterConverter.Converters;
using RasterConverter.Data;

namespace RasterConverter.Controllers;

/// <summary>
/// </summary>
[Route("/[controller]/[action]")]
public class DebugController : Controller
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="converterService"></param>
    /// <param name="file"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<IActionResult> Convert(
        [FromServices] FileConverterService converterService,
        [Required] IFormFile file)
    {
        try
        {
            using Stream inputStream = file.OpenReadStream();
            FileConvertResult data = await converterService.ConvertAsync(new StreamFile(inputStream, file.FileName), HttpContext.RequestAborted);

            using MemoryStream mem = new();
            using (ZipArchive zip = new(mem, ZipArchiveMode.Create))
            {
                foreach (StreamFile lf in data.ConvertedFiles)
                {
                    ZipArchiveEntry entry = zip.CreateEntry(lf.Name, CompressionLevel.Optimal);
                    using Stream entryStream = entry.Open();
                    await lf.Stream.CopyToAsync(entryStream);
                }
            }

            return new FileContentResult(mem.ToArray(), "application/zip") { FileDownloadName = "converted.zip" };
        }
        catch (Exception e)
        {
            return StatusCode(500, e.ToString());
        }
    }
}