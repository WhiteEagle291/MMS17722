using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace MMS17722.Server.Filters;

public class GrayscaleFilter : IImageFilter
{
    public string Name => "grayscale";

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

                    byte gray = (byte)(
                        0.299 * p.R +
                        0.587 * p.G +
                        0.114 * p.B);

                    row[x] = new Rgba32(
                        gray,
                        gray,
                        gray,
                        p.A);
                }
            }
        });

        return result;
    }
}