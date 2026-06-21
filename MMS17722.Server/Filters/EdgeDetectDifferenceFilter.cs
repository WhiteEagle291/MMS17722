using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace MMS17722.Server.Filters;

public class EdgeDetectDifferenceFilter : IImageFilter
{
    public string Name => "edgedetectdifference";

    private readonly int[,] kernel =
    {
        {  0, -1,  0 },
        { -1,  4, -1 },
        {  0, -1,  0 }
    };

    public Image<Rgba32> Apply(
        Image<Rgba32> image,
        Dictionary<string, object>? parameters)
    {
        var source = image.Clone();
        var result = image.Clone();

        for (int y = 1; y < source.Height - 1; y++)
        {
            for (int x = 1; x < source.Width - 1; x++)
            {
                int r = 0;
                int g = 0;
                int b = 0;

                for (int ky = -1; ky <= 1; ky++)
                {
                    for (int kx = -1; kx <= 1; kx++)
                    {
                        var pixel = source[x + kx, y + ky];
                        int k = kernel[ky + 1, kx + 1];

                        r += pixel.R * k;
                        g += pixel.G * k;
                        b += pixel.B * k;
                    }
                }

                r = Math.Clamp(r, 0, 255);
                g = Math.Clamp(g, 0, 255);
                b = Math.Clamp(b, 0, 255);

                result[x, y] = new Rgba32(
                    (byte)r,
                    (byte)g,
                    (byte)b,
                    source[x, y].A);
            }
        }

        return result;
    }
}