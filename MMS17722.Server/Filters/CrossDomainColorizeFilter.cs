using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace MMS17722.Server.Filters;

public class CrossDomainColorizeFilter : IImageFilter
{
    public string Name => "crossdomaincolorize";

    public Image<Rgba32> Apply(
        Image<Rgba32> image,
        Dictionary<string, object>? parameters)
    {
        var result = image.Clone();

        result.ProcessPixelRows(accessor =>
        {
            for (int y = 0; y < accessor.Height; y++)
            {
                Span<Rgba32> row = accessor.GetRowSpan(y);

                for (int x = 0; x < row.Length; x++)
                {
                    var p = row[x];

                    int gray = (int)(
                        0.299 * p.R +
                        0.587 * p.G +
                        0.114 * p.B);

                    if (gray < 64)
                    {
                        row[x] = new Rgba32(
                            0,
                            0,
                            (byte)(128 + gray * 2),
                            p.A);
                    }
                    else if (gray < 128)
                    {
                        row[x] = new Rgba32(
                            (byte)((gray - 64) * 4),
                            0,
                            255,
                            p.A);
                    }
                    else if (gray < 192)
                    {
                        row[x] = new Rgba32(
                            255,
                            (byte)((gray - 128) * 4),
                            0,
                            p.A);
                    }
                    else
                    {
                        row[x] = new Rgba32(
                            255,
                            255,
                            (byte)((gray - 192) * 4),
                            p.A);
                    }
                }
            }
        });

        return result;
    }
}