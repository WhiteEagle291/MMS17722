using Microsoft.AspNetCore.Mvc;
using MMS17722.Server.Storage;
using MMS17722.Server.Models;
using MMS17722.Shared.DTOs;
using MMS17722.Server.MSI;

using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using MMS17722.Server.Services;

namespace MMS17722.Server.Controllers;

[ApiController]
[Route("api/images")]
public class ImageController : ControllerBase
{
    private readonly ImageStorage _storage;
    private readonly FilterRegistry _registry;

    public ImageController(
        ImageStorage storage,
        FilterRegistry registry)
    {
        _storage = storage;
        _registry = registry;
    }

    [HttpGet("ping")]
    public IActionResult Ping()
    {
        return Ok("Server radi");
    }

    [HttpPost("upload")]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file == null)
            return BadRequest("Nije poslata slika.");

        using var stream = file.OpenReadStream();

        var image = await Image.LoadAsync<Rgba32>(stream);

        var session = new ImageSession
        {
            Image = image,
            FileName = file.FileName,
            CreatedAt = DateTime.UtcNow
        };

        _storage.Add(session);

        return Ok(new UploadResponse
        {
            ImageId = session.Id
        });
    }

    [HttpGet("{id}")]
    public IActionResult GetImage(string id)
    {
        var session = _storage.Get(id);

        if (session == null)
            return NotFound("Slika nije pronađena.");

        var ms = new MemoryStream();

        session.Image!.SaveAsPng(ms);

        ms.Position = 0;

        return File(ms, "image/png");
    }

    [HttpGet("{id}/export-msi")]
    public IActionResult ExportMsi(string id)
    {
        var session = _storage.Get(id);

        if (session == null)
            return NotFound("Slika nije pronađena.");

        byte[] msiBytes =
            MSIEncoder.Encode(session.Image!);

        return File(
            msiBytes,
            "application/octet-stream",
            $"{id}.msi");
    }

    [HttpPost("import-msi")]
    public async Task<IActionResult> ImportMsi(
    IFormFile file)
    {
        if (file == null)
            return BadRequest();

        using var ms = new MemoryStream();

        await file.CopyToAsync(ms);

        var image =
            MSIDecoder.Decode(
                ms.ToArray());

        var session =
            new ImageSession
            {
                Image = image,
                FileName = file.FileName,
                CreatedAt = DateTime.UtcNow
            };

        _storage.Add(session);

        return Ok(new UploadResponse
        {
            ImageId = session.Id
        });
    }

    [HttpPost("filter")]
    public IActionResult ApplyFilter(
    [FromBody] FilterRequest request)
    {
        var session = _storage.Get(request.ImageId);

        if (session == null)
            return NotFound("Slika nije pronađena.");

        var filter = _registry.Get(request.FilterName);

        if (filter == null)
            return BadRequest("Filter ne postoji.");

        session.Image = filter.Apply(
            session.Image!,
            request.Parameters);

        return Ok();
    }

    [HttpPost("batch")]
    public IActionResult ApplyBatch(
    [FromBody] BatchFilterRequest request)
    {
        var session = _storage.Get(request.ImageId);

        if (session == null)
            return NotFound("Slika nije pronađena.");

        foreach (var filterRequest in request.Filters)
        {
            var filter = _registry.Get(filterRequest.FilterName);

            if (filter == null)
                return BadRequest(
                    $"Filter '{filterRequest.FilterName}' ne postoji.");

            session.Image = filter.Apply(
                session.Image!,
                filterRequest.Parameters);
        }

        return Ok(new
        {
            Message = "Batch uspešno izvršen."
        });
    }
}