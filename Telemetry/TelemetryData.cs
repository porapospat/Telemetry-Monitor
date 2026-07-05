namespace MONITOR
{
    /// <summary>
    /// Структуры данных телеметрии бортовой системы
    /// </summary>
    internal static class TelemetryData
    {
        /// <summary>
        /// Инерциальные данные: углы ориентации, показания акселерометра и гироскопа
        /// </summary>
        public struct Imu
        {
            public float X;  // крен
            public float Y;  // тангаж
            public float Z;  // курс (рысканье)
            public float Ax; // ускорение по оси X
            public float Ay; // ускорение по оси Y
            public float Az; // ускорение по оси Z
            public float Gx; // угловая скорость по оси X
            public float Gy; // угловая скорость по оси Y
            public float Gz; // угловая скорость по оси Z
        }

        /// <summary>
        /// Навигационные данные
        /// </summary>
        public struct Gps
        {
            public float Latitude;  // широта
            public float Longitude; // долгота
        }

        /// <summary>
        /// Барометрические данные
        /// </summary>
        public struct Barometer
        {
            public float Pressure;      // давление 
            public float Temperature;   // температура
        }

        /// <summary>
        /// Данные электропитания 
        /// </summary>
        public struct Battery
        {
            public float Voltage;   // напряжение
            public float Current;   // ток
            public float Power;     // мощность
            public float Soc;       // заряд батареи
        }
    }
}
