namespace MONITOR.Communication.Protocol
{
    /// <summary>
    /// Константы кадра протокола: [0x7E][0x7B][ID][LEN][DATA…][CRC16]
    /// </summary>
    internal static class ProtocolConstants
    {
        internal const byte SyncByte1 = 0x7E;
        internal const byte SyncByte2 = 0x7B;
        internal const int HeaderLength = 2;
        internal const int CrcLength = 2;
    }

    /// <summary>
    /// Разобранный кадр телеметрии
    /// </summary>
    internal struct ProtocolMessage
    {
        public byte[] Header;
        public byte Id;
        public byte Length;
        public byte[] Data;
        public byte[] Crc;
    }
}
