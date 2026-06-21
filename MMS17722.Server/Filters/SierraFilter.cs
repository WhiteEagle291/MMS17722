using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace MMS17722.Server.Filters;

public class SierraFilter : IImageFilter
{
    public string Name => "sierra";

    public Image<Rgba32> Apply(
        Image<Rgba32> image,
        Dictionary<string, object>? parameters)
    {
        var result = image.Clone();

        for (int y = 0; y < result.Height - 2; y++)
        {
            for (int x = 1; x < result.Width - 2; x++)
            {
                var oldPixel = result[x, y];

                int gray = (int)(
                    0.299 * oldPixel.R +
                    0.587 * oldPixel.G +
                    0.114 * oldPixel.B);

                int newValue = gray < 128 ? 0 : 255;

                int error = gray - newValue;

                result[x, y] = new Rgba32(
                    (byte)newValue,
                    (byte)newValue,
                    (byte)newValue,
                    oldPixel.A);

                Spread(result, x + 1, y, error, 5.0 / 32.0);
                Spread(result, x + 2, y, error, 3.0 / 32.0);

                Spread(result, x - 1, y + 1, error, 2.0 / 32.0);
                Spread(result, x, y + 1, error, 4.0 / 32.0);
                Spread(result, x + 1, y + 1, error, 5.0 / 32.0);
                Spread(result, x + 2, y + 1, error, 2.0 / 32.0);

                Spread(result, x, y + 2, error, 3.0 / 32.0);
                Spread(result, x + 1, y + 2, error, 2.0 / 32.0);
            }
        }

        return result;
    }

    private void Spread(
        Image<Rgba32> image,
        int x,
        int y,
        int error,
        double factor)
    {
        if (x < 0 || y < 0 ||
            x >= image.Width ||
            y >= image.Height)
            return;

        var p = image[x, y];

        int gray = (int)(
            0.299 * p.R +
            0.587 * p.G +
            0.114 * p.B);

        gray += (int)(error * factor);

        gray = Math.Clamp(gray, 0, 255);

        image[x, y] = new Rgba32(
            (byte)gray,
            (byte)gray,
            (byte)gray,
            p.A);
    }
}