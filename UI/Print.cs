using System;
using System.Windows.Forms;

namespace MONITOR
{
    internal static class Print
    {
        #region Поля и константы

        internal static string[][] data;

        private const int ColName = 0;
        private const int ColValue = 1;
        private const int ColGroup = 2;
        private const int ColVisible = 3;

        private const int GraphParamFirstIndex = 6;
        private const int GraphParamLastIndex = 11;

        private const double SeaLevelPressurePa = 101325.0;

        #endregion

        #region Инициализация

        /// <summary>
        /// Заполнение ListView начальным списком принятых параметров телеметрии
        /// </summary>
        internal static void Init(Form1 form1)
        {
            form1.mListViewData.BeginUpdate();
            form1.mListViewData.Items.Clear();
            form1.mListViewData.Groups.Clear();
            form1.mListViewData.ShowGroups = false;

            data = new[]
            {
                new[] { "X",       " ", "0", "0" }, // Крен
                new[] { "Y",       " ", "0", "0" }, // Тангаж
                new[] { "Z",       " ", "0", "0" }, // Курс
                new[] { "Широта",  " ", "0", "0" }, // Широта
                new[] { "Долгота", " ", "0", "0" }, // Долгота
                new[] { "Высота",  "",  "0", "0" }, // Барометрическая высота
                new[] { "Gx",      " ", "G", "0" }, // Данные гироскопа (угловые скорости по трём осям)
                new[] { "Gy",      " ", "G", "0" },
                new[] { "Gz",      " ", "G", "0" },
                new[] { "Ax",      " ", "G", "0" }, // Данные акселерометра (линейные ускорения по трём осям)
                new[] { "Ay",      " ", "G", "0" },
                new[] { "Az",      " ", "G", "0" },
                new[] { "U, В",    " ", "0", "0" }, // Напряжение
                new[] { "I, А",    " ", "0", "0" }, // Ток
                new[] { "P, Вт",   " ", "0", "0" }, // Мощность
                new[] { "SOC, %",  " ", "0", "0" }, // Уровень заряда
            };

            for (int i = 0; i < data.Length; i++)
            {
                form1.mListViewData.Items.Add(data[i][ColName]).SubItems.Add(data[i][ColValue]);
            }

            form1.mListViewData.EndUpdate();
        }

        #endregion

        #region Обновление данных

        /// <summary>
        /// Обновление значения в ListView из массива data
        /// </summary>
        /// <param name="form1"></param>
        internal static void SetValue(Form1 form1)
        {
            form1.mListViewData.BeginUpdate();
            try
            {
                for (int i = 0; i < data.Length; i++)
                {
                    string value = data[i][ColValue];
                    if (form1.mListViewData.Items[i].SubItems[ColValue].Text != value)
                    {
                        form1.mListViewData.Items[i].SubItems[ColValue].Text = value;
                    }
                }
            }
            finally
            {
                form1.mListViewData.EndUpdate();
            }
        }

        /// <summary>
        /// Присвоение актуальных данных полям таблицы параметров
        /// </summary>
        /// <param name="DATA"></param>
        internal static void GetData(TelemetryData.Imu imu)
        {
            data[0][ColValue] = Math.Round(imu.X, 5).ToString("F5");    // Крен
            data[1][ColValue] = Math.Round(imu.Y, 5).ToString("F5");    // Тангаж
            data[2][ColValue] = Math.Round(imu.Z, 5).ToString("F5");    // Курс (Рысканье)
            data[3][ColValue] = Convert.ToString(TelemetryParser.Gps.Latitude);     // Широта
            data[4][ColValue] = Convert.ToString(TelemetryParser.Gps.Longitude);    // Долгота
            // Преобразование давления в барометрическую высоту:
            // h = 44330 * (1 - (P / P0)^(1/5.255)), где P0 = 101325 Па
            double pressure = TelemetryParser.Barometer.Pressure;
            double altitude = 44330.0 * (1.0 - Math.Pow(pressure / SeaLevelPressurePa, 1.0 / 5.255));
            data[5][ColValue] = Math.Round(altitude, 2).ToString("F2");  // Высота, м
            data[6][ColValue] = Math.Round(imu.Gx, 5).ToString("F5");    // Гироскоп X
            data[7][ColValue] = Math.Round(imu.Gy, 5).ToString("F5");    // Гироскоп Y
            data[8][ColValue] = Math.Round(imu.Gz, 5).ToString("F5");    // Гироскоп Z
            data[9][ColValue] = Math.Round(imu.Ax, 5).ToString("F5");    // Акселерометр X
            data[10][ColValue] = Math.Round(imu.Ay, 5).ToString("F5");   // Акселерометр Y
            data[11][ColValue] = Math.Round(imu.Az, 5).ToString("F5");   // Акселерометр Z
            data[12][ColValue] = Math.Round(TelemetryParser.Battery.Voltage, 3).ToString("F3"); // Напряжение
            data[13][ColValue] = Math.Round(TelemetryParser.Battery.Current, 3).ToString("F3"); // Ток
            data[14][ColValue] = Math.Round(TelemetryParser.Battery.Power, 3).ToString("F3");   // Мощность
            data[15][ColValue] = Math.Round(TelemetryParser.Battery.Soc, 1).ToString("F1");     // Заряд
        }

        #endregion

        #region Видимость параметров на графиках

        /// <summary>
        /// Показать меню для выбранного параметра отображаемых данных на графиках
        /// </summary>
        /// <param name="form1"></param>
        internal static void StripMenuShow(Form1 form1)
        {
            var focusedItem = form1.mListViewData.FocusedItem;

            if (focusedItem != null
                && focusedItem.Index >= GraphParamFirstIndex
                && focusedItem.Index <= GraphParamLastIndex)
            {
                bool isVisible = GetParameterVisibility(focusedItem.Index);
                //form1.MenuItem1.Text = isVisible ? "Скрыть график" : "Показать график";
                form1.contextMenuStrip.Show(Cursor.Position);
            }
        }

        /// <summary>
        /// Получение текущего состояния видимости параметра, отображаемого на графике (Ax, Ay, Az, Gx, Gy, Gz)
        /// </summary>
        internal static bool GetParameterVisibility(int index)
        {
            if (index >= 0 && index < data.Length)
            {
                return data[index][ColVisible] == "1";
            }

            return false;
        }

        /// <summary>
        /// Установка состояния видимости параметра, отображаемого на графике (Ax, Ay, Az, Gx, Gy, Gz)
        /// </summary>
        internal static void SetParameterVisibility(int index, bool isVisible)
        {
            if (index >= 0 && index < data.Length)
            {
                data[index][ColVisible] = isVisible ? "1" : "0";
            }
        }

        #endregion
    }
}
