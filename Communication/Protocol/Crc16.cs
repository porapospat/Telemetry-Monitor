namespace MONITOR.Communication.Protocol
{
    /// <summary>
    /// Вычисление контрольной суммы CRC16 для поля DATA кадра протокола
    /// </summary>
    internal static class Crc16
    {
        internal static ushort Calculate(byte[] buffer, int length)
        {
            ushort crc = 0xFFFF;

            for (int pos = 0; pos < length; pos++)
            {
                crc ^= buffer[pos];
                for (int i = 0; i < 8; i++)
                {
                    if ((crc & 0x0001) != 0)
                    {
                        crc = (ushort)((crc >> 1) ^ 0xA001);
                    }
                    else
                    {
                        crc >>= 1;
                    }
                }
            }

            return crc;
        }

        internal static bool Verify(byte[] data, int length, ushort receivedCrc)
        {
            return Calculate(data, length) == receivedCrc;
        }
    }
}
