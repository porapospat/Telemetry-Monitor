namespace MONITOR.Communication.Protocol
{
    /// <summary>
    /// Потоковый разбор входящих байтов в кадры протокола с проверкой CRC16
    /// </summary>
    internal sealed class FrameParser
    {
        private enum ParseState
        {
            WaitSync1,
            WaitSync2,
            Id,
            Length,
            Data,
            CrcLow,
            CrcHigh
        }

        private ParseState state = ParseState.WaitSync1;
        private int dataIndex;
        private ProtocolMessage current;

        internal void Reset()
        {
            state = ParseState.WaitSync1;
            dataIndex = 0;
            current = default;
        }

        /// <summary>
        /// Обрабатывает очередной байт потока. Возвращает true, если собран валидный кадр
        /// </summary>
        internal bool TryProcessByte(byte value, out ProtocolMessage message)
        {
            message = default;

            switch (state)
            {
                case ParseState.WaitSync1:
                    if (value == ProtocolConstants.SyncByte1)
                    {
                        current.Header = new byte[ProtocolConstants.HeaderLength];
                        current.Header[0] = value;
                        state = ParseState.WaitSync2;
                    }
                    break;

                case ParseState.WaitSync2:
                    if (value == ProtocolConstants.SyncByte2)
                    {
                        current.Header[1] = value;
                        state = ParseState.Id;
                    }
                    else
                    {
                        Reset();
                        if (value == ProtocolConstants.SyncByte1)
                        {
                            current.Header = new byte[ProtocolConstants.HeaderLength];
                            current.Header[0] = value;
                            state = ParseState.WaitSync2;
                        }
                    }
                    break;

                case ParseState.Id:
                    current.Id = value;
                    state = ParseState.Length;
                    break;

                case ParseState.Length:
                    current.Length = value;
                    if (current.Length == 0)
                    {
                        Reset();
                        break;
                    }

                    dataIndex = 0;
                    current.Data = new byte[current.Length];
                    state = ParseState.Data;
                    break;

                case ParseState.Data:
                    current.Data[dataIndex++] = value;
                    if (dataIndex == current.Length)
                    {
                        state = ParseState.CrcLow;
                    }
                    break;

                case ParseState.CrcLow:
                    current.Crc = new byte[ProtocolConstants.CrcLength];
                    current.Crc[0] = value;
                    state = ParseState.CrcHigh;
                    break;

                case ParseState.CrcHigh:
                    current.Crc[1] = value;
                    ushort receivedCrc = (ushort)(current.Crc[0] | (current.Crc[1] << 8));
                    bool isValid = Crc16.Verify(current.Data, current.Length, receivedCrc);

                    message = current;
                    Reset();

                    return isValid;
            }

            return false;
        }
    }
}
