using System;

public static class TelemetryBuffer
{
    public static byte[] ToBuffer(long reading)
    {
        (byte prefix, byte[] payload) = reading switch
        {
            >= short.MinValue and < 0 => ((byte)(256 - 2), BitConverter.GetBytes((short)reading)),
            >= 0 and <= ushort.MaxValue => ((byte)2, BitConverter.GetBytes((ushort)reading)),
            >= int.MinValue and <= int.MaxValue => ((byte)(256 - 4), BitConverter.GetBytes((int)reading)),
            > int.MaxValue and <= uint.MaxValue => ((byte)4, BitConverter.GetBytes((uint)reading)),
            _ => ((byte)(256 - 8), BitConverter.GetBytes(reading))
        };

        var buffer = new byte[9];
        buffer[0] = prefix;
        payload.CopyTo(buffer, 1); // 比 Array.Copy 更简短
        return buffer;
    }

    public static long FromBuffer(byte[] buffer) => buffer[0] switch
    {
        2 => BitConverter.ToUInt16(buffer, 1),
        4 => BitConverter.ToUInt32(buffer, 1),
        256 - 2 => BitConverter.ToInt16(buffer, 1),
        256 - 4 => BitConverter.ToInt32(buffer, 1),
        256 - 8 => BitConverter.ToInt64(buffer, 1),
        _ => 0
    };
}
