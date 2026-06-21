namespace MMS17722.Server.MSI;

public static class CRC32Helper
{
    private static readonly uint[] Table =
        GenerateTable();

    private static uint[] GenerateTable()
    {
        uint[] table = new uint[256];

        for (uint i = 0; i < 256; i++)
        {
            uint crc = i;

            for (int j = 0; j < 8; j++)
            {
                if ((crc & 1) == 1)
                    crc =
                        0xEDB88320 ^
                        (crc >> 1);
                else
                    crc >>= 1;
            }

            table[i] = crc;
        }

        return table;
    }

    public static uint Compute(byte[] bytes)
    {
        uint crc = 0xFFFFFFFF;

        foreach (byte b in bytes)
        {
            uint index =
                (crc ^ b) & 0xFF;

            crc =
                Table[index] ^
                (crc >> 8);
        }

        return ~crc;
    }
}