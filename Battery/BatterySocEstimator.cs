using System;

namespace MONITOR
{
    /// <summary>
    /// Оценка уровня заряда (SOC): кулоновский счётчик + коррекция по напряжению в режиме покоя.
    /// Рассчитано для Li-ion/LiPo (номинал ~3,7 В, диапазон 3,0–4,2 В на ячейку).
    /// </summary>
    public sealed class BatterySocEstimator
    {
        #region Параметры аккумулятора

        /// <summary>Ёмкость аккумулятора, мА·ч.</summary>
        public float CapacityMah { get; set; }

        /// <summary>Напряжение 100 % заряда, В.</summary>
        public float VoltageFullV { get; set; }

        /// <summary>Напряжение 0 % (отсечка), В.</summary>
        public float VoltageEmptyV { get; set; }

        /// <summary>Порог «покоя»: |I| ниже — коррекция по напряжению.</summary>
        public float IdleCurrentA { get; set; }

        /// <summary>Напряжение полного заряда для сброса счётчика, В.</summary>
        public float FullChargeVoltageV { get; set; }

        #endregion

        #region Состояние оценки

        /// <summary>Текущий уровень заряда, %.</summary>
        public float SocPercent { get; private set; }

        /// <summary>Уровень заряда по напряжению (без кулоновского счёта), %.</summary>
        public float SocFromVoltagePercent { get; private set; }

        /// <summary>Оставшаяся ёмкость, мА·ч.</summary>
        public float RemainingMah { get; private set; }

        private float remainingMah;
        private bool initialized;
        private DateTime? lastUpdateUtc;

        #endregion

        #region Конструктор и сброс

        /// <summary>
        /// Создаёт оценщик SOC с параметрами Li-ion/LiPo по умолчанию (10 А·ч, 3,0–4,2 В).
        /// </summary>
        public BatterySocEstimator()
        {
            CapacityMah = 10000f;
            VoltageFullV = 4.2f;
            VoltageEmptyV = 3.0f;
            IdleCurrentA = 0.05f;
            FullChargeVoltageV = 4.15f;
            SocPercent = 100f;
            remainingMah = CapacityMah;
            RemainingMah = remainingMah;
        }

        /// <summary>
        /// Сбрасывает кулоновский счётчик на 100 % заряда.
        /// </summary>
        public void ResetToFull()
        {
            remainingMah = CapacityMah;
            RemainingMah = remainingMah;
            SocPercent = 100f;
            initialized = true;
            lastUpdateUtc = null;
        }

        #endregion

        #region Обновление SOC

        /// <summary>
        /// Обновление SOC по напряжению шины и току
        /// </summary>
        /// <param name="busVoltageV"></param>
        /// <param name="currentA"></param>
        /// <returns> SOC, % </returns>
        public float Update(float busVoltageV, float currentA)
        {
            if (CapacityMah <= 0f)
            {
                SocPercent = 0f;
                return SocPercent;
            }

            DateTime now = DateTime.UtcNow;
            float dtHours = 0f;
            if (lastUpdateUtc.HasValue)
            {
                dtHours = (float)(now - lastUpdateUtc.Value).TotalHours;
                // Игнорируем слишком большой или отрицательный интервал между измерениями
                if (dtHours < 0f || dtHours > 0.5f)
                    dtHours = 0f;
            }
            lastUpdateUtc = now;

            SocFromVoltagePercent = SocFromVoltage(busVoltageV);

            // Первое измерение: инициализация счётчика по напряжению
            if (!initialized)
            {
                remainingMah = CapacityMah * SocFromVoltagePercent / 100f;
                initialized = true;
            }

            if (busVoltageV >= FullChargeVoltageV && Math.Abs(currentA) < IdleCurrentA)
            {
                remainingMah = CapacityMah; // полный заряд в режиме покоя
            }
            else if (busVoltageV <= VoltageEmptyV)
            {
                remainingMah = 0f; // разряд до отсечки
            }
            else if (dtHours > 0f)
            {
                float deltaMah = currentA * dtHours * 1000f;
                remainingMah -= deltaMah; // кулоновский счёт: ΔQ = I × Δt

                if (Math.Abs(currentA) < IdleCurrentA)
                {
                    // В покое: плавная подстройка к SOC по напряжению (75 % счётчик + 25 % U)
                    float targetMah = CapacityMah * SocFromVoltagePercent / 100f;
                    remainingMah = 0.75f * remainingMah + 0.25f * targetMah;
                }
            }

            remainingMah = Clamp(remainingMah, 0f, CapacityMah);
            RemainingMah = remainingMah;
            SocPercent = Clamp(100f * remainingMah / CapacityMah, 0f, 100f);
            return SocPercent;
        }

        #endregion

        #region Вспомогательные методы

        /// <summary>
        /// Линейная оценка SOC по напряжению в диапазоне VoltageEmptyV…VoltageFullV.
        /// </summary>
        private float SocFromVoltage(float voltageV)
        {
            float range = VoltageFullV - VoltageEmptyV;
            if (range <= 0f)
                return 0f;

            return Clamp((voltageV - VoltageEmptyV) / range * 100f, 0f, 100f);
        }

        /// <summary>
        /// Ограничивает значение заданным диапазоном.
        /// </summary>
        private static float Clamp(float value, float min, float max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        #endregion
    }
}
