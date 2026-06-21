using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace MMS17722.Server.Filters;

public interface IImageFilter
{
    string Name { get; }

    Image<Rgba32> Apply(
        Image<Rgba32> image,
        Dictionary<string, object>? parameters);
}