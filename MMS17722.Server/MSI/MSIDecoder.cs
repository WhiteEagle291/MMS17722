using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace MMS17722.Server.MSI;

public static class MSIDecoder
{
    public static Image<Rgba32> Decode(byte[] data)
    {
        if (data == null || data.Length < 32)
            throw new Exception("Neispravan MSI fajl.");

        uint storedCrc = BitConverter.ToUInt32(
            data,
            data.Length - 4);

        byte[] content = data
            .Take(data.Length - 4)
            .ToArray();

        uint calculatedCrc =
            CRC32Helper.Compute(content);

        if (storedCrc != calculatedCrc)
            throw new Exception(
                "CRC32 validacija nije prošla.");

        using var ms = new MemoryStream(content);
        using var reader = new BinaryReader(ms);

        string magic =
            new string(reader.ReadChars(4));

        if (magic != "MSI0")
            throw new Exception(
                "Neispravan MSI magic.");

        ushort version =
            reader.ReadUInt16();

        if (version != 1)
            throw new Exception(
                "Nepodržana MSI verzija.");

        ushort headerLen =
            reader.ReadUInt16();

        int width =
            reader.ReadInt32();

        int height =
            reader.ReadInt32();

        if (width <= 0 || height <= 0)
            throw new Exception(
                "Neispravne dimenzije slike.");

        byte channels =
            reader.ReadByte();

        byte colorSpace =
            reader.ReadByte();

        byte compression =
            reader.ReadByte();

        reader.ReadByte(); // reserved

        int metaLen =
            reader.ReadInt32();

        int pixelLen =
            reader.ReadInt32();

        if (metaLen < 0 || pixelLen < 0)
            throw new Exception(
                "Neispravno zaglavlje.");

        if (metaLen > 0)
            reader.ReadBytes(metaLen);

        var image =
            new Image<Rgba32>(
                width,
                height);

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (reader.BaseStream.Position + 3 >
                    reader.BaseStream.Length)
                {
                    throw new Exception(
                        "Neočekivan kraj MSI fajla.");
                }

                byte r = reader.ReadByte();
                byte g = reader.ReadByte();
                byte b = reader.ReadByte();

                image[x, y] =
                    new Rgba32(
                        r,
                        g,
                        b);
            }
        }

        return image;
    }
}