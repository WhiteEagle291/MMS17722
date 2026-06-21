using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace MMS17722.Server.Filters;

public class RandomJitterFilter : IImageFilter
{
    public string Name => "randomjitter";

    public Image<Rgba32> Apply(
        Image<Rgba32> image,
        Dictionary<string, object>? parameters)
    {
        int radius = 3;

        if (parameters != null &&
            parameters.ContainsKey("radius"))
        {
            if (parameters["radius"] is System.Text.Json.JsonElement element)
            {
                radius = element.GetInt32();
            }
        }

        var source = image.Clone();
        var result = image.Clone();

        Random rnd = new Random();

        for (int y = 0; y < source.Height; y++)
        {
            for (int x = 0; x < source.Width; x++)
            {
                int nx = x + rnd.Next(-radius, radius + 1);
                int ny = y + rnd.Next(-radius, radius + 1);

                nx = Math.Clamp(nx, 0, source.Width - 1);
                ny = Math.Clamp(ny, 0, source.Height - 1);

                result[x, y] = source[nx, ny];
            }
        }

        return result;
    }
}