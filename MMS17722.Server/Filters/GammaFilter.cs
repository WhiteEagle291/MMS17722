using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace MMS17722.Server.Filters;

public class GammaFilter : IImageFilter
{
    public string Name => "gamma";

    public Image<Rgba32> Apply(
        Image<Rgba32> image,
        Dictionary<string, object>? parameters)
    {
        double gamma = 1.0;

        if (parameters != null &&
    parameters.TryGetValue("gamma", out var value))
        {
            if (value is System.Text.Json.JsonElement json)
            {
                gamma = json.GetDouble();
            }
        }
        var result = image.Clone();

        result.ProcessPixelRows(accessor =>
        {
            for (int y = 0; y < accessor.Height; y++)
            {
                Span<Rgba32> row = accessor.GetRowSpan(y);

                for (int x = 0; x < row.Length; x++)
                {
                    var p = row[x];

                    byte r = Correct(p.R, gamma);
                    byte g = Correct(p.G, gamma);
                    byte b = Correct(p.B, gamma);

                    row[x] = new Rgba32(
                        r,
                        g,
                        b,
                        p.A);
                }
            }
        });

        return result;
    }

    private static byte Correct(byte value, double gamma)
    {
        double normalized = value / 255.0;

        normalized = Math.Pow(normalized, 1.0 / gamma);

        return (byte)(normalized * 255);
    }
}