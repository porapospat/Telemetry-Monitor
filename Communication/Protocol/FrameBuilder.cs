using System;
using System.Collections.Generic;

namespace MONITOR.Communication.Protocol
{
    /// <summary>
    /// Сборка исходящих кадров протокола
    /// </summary>
    internal static class FrameBuilder
    {
        internal static byte[] Build(byte id, byte[] data)
        {
            byte length = (byte)(data?.Length ?? 0);
            ushort crc16 = Crc16.Calculate(data ?? Array.Empty<byte>(), length);

            var packet = new List<byte>(ProtocolConstants.HeaderLength + 2 + length + ProtocolConstants.CrcLength)
            {
                ProtocolConstants.SyncByte1,
                ProtocolConstants.SyncByte2,
                id,
                length
            };

            if (length > 0)
            {
                packet.AddRange(data);
            }

            packet.Add((byte)(crc16 & 0xFF));
            packet.Add((byte)(crc16 >> 8));

            return packet.ToArray();
        }
    }
}
