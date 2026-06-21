using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace MMS17722.Server.MSI;

public static class MSIEncoder
{
    public static byte[] Encode(
        Image<Rgba32> image)
    {
        using var ms = new MemoryStream();
        using var writer = new BinaryWriter(ms);

        writer.Write(new byte[]
        {
            (byte)'M',
            (byte)'S',
            (byte)'I',
            (byte)'0'
        });

        writer.Write((ushort)1);

        writer.Write((ushort)28);

        writer.Write(image.Width);

        writer.Write(image.Height);

        writer.Write((byte)3);

        writer.Write((byte)1);

        writer.Write((byte)0);

        writer.Write((byte)0);

        writer.Write(0);

        int pixelLength =
            image.Width *
            image.Height *
            3;

        writer.Write(pixelLength);

        for (int y = 0; y < image.Height; y++)
        {
            for (int x = 0; x < image.Width; x++)
            {
                var p = image[x, y];

                writer.Write(p.R);
                writer.Write(p.G);
                writer.Write(p.B);
            }
        }

        writer.Flush();

        byte[] withoutCRC =
            ms.ToArray();

        uint crc =
            CRC32Helper.Compute(
                withoutCRC);

        writer.Write(crc);

        writer.Flush();

        return ms.ToArray();
    }
}