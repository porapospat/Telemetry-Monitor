using System;
using MONITOR.Communication.Protocol;

namespace MONITOR
{
    /// <summary>
    /// Разбор входящих кадров телеметрии и хранение актуальных значений датчиков
    /// </summary>
    internal static class TelemetryParser
    {
        private static readonly object SyncRoot = new object();
        private static readonly SimpleMovingAverage SmaRoll = new SimpleMovingAverage(k: 9);
        private static readonly SimpleMovingAverage SmaPitch = new SimpleMovingAverage(k: 9);

        public static readonly BatterySocEstimator BatterySoc = new BatterySocEstimator();

        public static TelemetryData.Imu Imu;
        public static TelemetryData.Gps Gps;
        public static TelemetryData.Barometer Barometer;
        public static TelemetryData.Battery Battery;

        /// <summary>
        /// Разбор входящего сообщения по протоколу и обновление данных телеметрии
        /// </summary>
        internal static void Parse(ProtocolMessage message)
        {
            switch (message.Id)
            {
                case 0x01:
                    ParseImuMessage(message.Data);
                    Print.GetData(Imu);
                    break;

                case 0x02:
                    ParseGpsMessage(message.Data);
                    Print.GetData(Imu);
                    break;

                case 0x03:
                    ParseBarometerMessage(message.Data);
                    Print.GetData(Imu);
                    break;

                case 0x04:
                    ParseBatteryMessage(message.Data);
                    Print.GetData(Imu);
                    break;
            }
        }

        /// <summary>
        /// Чтение данных для обновления UI
        /// </summary>
        internal static void Snapshot(
            out TelemetryData.Imu imu,
            out TelemetryData.Gps gps,
            out TelemetryData.Battery battery)
        {
            lock (SyncRoot)
            {
                imu = Imu;
                gps = Gps;
                battery = Battery;
            }
        }

        /// <summary>
        /// Разбор инерацильных данных 
        /// </summary>
        /// <param name="payload"></param>
        private static void ParseImuMessage(byte[] payload)
        {
            float roll = ReadPayloadFloat(payload, 0);
            float pitch = ReadPayloadFloat(payload, 4);
            float yaw = ReadPayloadFloat(payload, 8);

            float ax = ReadPayloadFloat(payload, 12);
            float ay = ReadPayloadFloat(payload, 16);
            float az = ReadPayloadFloat(payload, 20);

            float gx = ReadPayloadFloat(payload, 24);
            float gy = ReadPayloadFloat(payload, 28);
            float gz = ReadPayloadFloat(payload, 32);

            float rollAvg = SmaRoll.Update(roll);
            float pitchAvg = SmaPitch.Update(pitch);

            lock (SyncRoot)
            {
                Imu.Z = yaw;
                Imu.Ax = ax;
                Imu.Ay = ay;
                Imu.Az = az;
                Imu.Gx = gx;
                Imu.Gy = gy;
                Imu.Gz = gz;
                Imu.X = rollAvg;
                Imu.Y = pitchAvg;
            }
        }

        /// <summary>
        /// Разбор навигационных данных
        /// </summary>
        /// <param name="payload"></param>
        private static void ParseGpsMessage(byte[] payload)
        {
            lock (SyncRoot)
            {
                Gps.Latitude = ReadPayloadFloat(payload, 0);
                Gps.Longitude = ReadPayloadFloat(payload, 4);
            }
        }

        /// <summary>
        /// Разбор барометрических данных
        /// </summary>
        /// <param name="payload"></param>
        private static void ParseBarometerMessage(byte[] payload)
        {
            lock (SyncRoot)
            {
                Barometer.Pressure = ReadPayloadFloat(payload, 0);
                Barometer.Temperature = ReadPayloadFloat(payload, 4);
            }
        }

        /// <summary>
        /// Разбор данных элктропитания
        /// </summary>
        /// <param name="payload"></param>
        private static void ParseBatteryMessage(byte[] payload)
        {
            float busVoltage = ReadPayloadFloat(payload, 0);
            float current = ReadPayloadFloat(payload, 4);
            float power = ReadPayloadFloat(payload, 8);
            float soc = BatterySoc.Update(busVoltage, current);

            lock (SyncRoot)
            {
                Battery.Voltage = busVoltage;
                Battery.Current = current;
                Battery.Power = power;
                Battery.Soc = soc;
            }
        }

        private static float ReadPayloadFloat(byte[] payload, int offset)
        {
            return BitConverter.ToSingle(payload, offset);
        }
    }
}
