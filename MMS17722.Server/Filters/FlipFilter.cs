using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Advanced;
using SixLabors.ImageSharp.PixelFormats;

namespace MMS17722.Server.Filters;

public class FlipFilter : IImageFilter
{
    public string Name => "flip";

    public Image<Rgba32> Apply(
        Image<Rgba32> image,
        Dictionary<string, object>? parameters)
    {
        string direction = "horizontal";

        if (parameters != null &&
            parameters.ContainsKey("direction"))
        {
            direction = parameters["direction"]!
                .ToString()!
                .ToLower();
        }

        var result = image.Clone();

        int width = result.Width;
        int height = result.Height;

        if (direction == "horizontal")
        {
            result.ProcessPixelRows(accessor =>
            {
                for (int y = 0; y < height; y++)
                {
                    Span<Rgba32> row = accessor.GetRowSpan(y);

                    for (int x = 0; x < width / 2; x++)
                    {
                        (row[x], row[width - 1 - x]) =
                            (row[width - 1 - x], row[x]);
                    }
                }
            });
        }
        else if (direction == "vertical")
        {
            for (int y = 0; y < height / 2; y++)
            {
                Span<Rgba32> top =
                    result.DangerousGetPixelRowMemory(y).Span;

                Span<Rgba32> bottom =
                    result.DangerousGetPixelRowMemory(height - 1 - y).Span;

                for (int x = 0; x < width; x++)
                {
                    (top[x], bottom[x]) =
                        (bottom[x], top[x]);
                }
            }
        }

        return result;
    }
}