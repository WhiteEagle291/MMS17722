using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace MMS17722.Server.Models;

public class ImageSession
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public Image<Rgba32>? Image { get; set; }

    public string FileName { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}