using Serilog;
using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using MaterialSkin.Controls;

namespace MONITOR
{
    /// <summary>
    /// Мониторинг COM-портов
    /// </summary>
    internal class ComPortMonitor
    {
        #region Константы Windows API

        //Системное сообщение об изменении конфигурации оборудования 
        private const int WM_DEVICECHANGE = 0x0219;

        //Коды событий устройства
        private const int DBT_DEVICEARRIVAL = 0x8000;
        private const int DBT_DEVICEREMOVECOMPLETE = 0x8004;
        private const int DBT_DEVTYP_PORT = 0x00000003;

        #endregion

        #region Структуры Windows API

        //Базовая структура для получения информации доступных COM портов
        [StructLayout(LayoutKind.Sequential)]
        private struct DEV_BROADCAST_HDR
        {
            internal UInt32 dbch_size;
            internal UInt32 dbch_devicetype;
            internal UInt32 dbch_reserved;
        }

        //Структура для получения информации о COM-порте
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct DEV_BROADCAST_PORT
        {
            internal UInt32 dbcp_size;
            internal UInt32 dbcp_devicetype;
            internal UInt32 dbcp_reserved;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 255)]
            internal string dbcp_name;
        }

        #endregion

        #region Отслеживание событий изменения состава оборудования в системе

        /// <summary>
        /// Обработка системных сообщений об изменении конфигурации устройства 
        /// </summary>
        /// <param name="m">Системное сообщение</param>
        /// <param name="frm1">Ссылка на главную форму</param>
        public static void WndProc(ref Message m, Form1 frm1)
        {
            if (m.Msg == WM_DEVICECHANGE)
            {
                //Ловим событие по изменению доступных COM портов
                switch (m.WParam.ToInt32())
                {
                    case DBT_DEVICEARRIVAL:         //Подключение устройства
                        ProcessDeviceArrival(m.LParam, frm1);
                        break;
                    case DBT_DEVICEREMOVECOMPLETE:  //Извлечение устройства
                        ProcessDeviceRemoval(m.LParam, frm1);
                        break;
                }
            }
        }

        #endregion

        #region Обработчики событий системы

        /// <summary>
        /// Обработчик подключения устройства
        /// </summary>
        /// <param name="lParam">Указатель на структуру с информацией об устройстве</param>
        /// <param name="frm1"></param>
        private static void ProcessDeviceArrival(IntPtr lParam, Form1 frm1)
        {
            var header = (DEV_BROADCAST_HDR)Marshal.PtrToStructure(
                lParam, typeof(DEV_BROADCAST_HDR));

            if (header.dbch_devicetype == DBT_DEVTYP_PORT)
            {
                var port = (DEV_BROADCAST_PORT)Marshal.PtrToStructure(
                    lParam, typeof(DEV_BROADCAST_PORT));

                if (IsComPort(port.dbcp_name))
                {
                    string portName = ExtractPortName(port.dbcp_name);

                    //Дополнительные действия при подключении
                    OnComPortConnected(portName, frm1);
                }
            }
        }


        /// <summary>
        /// Обработчик извлечения устройства
        /// </summary>
        /// <param name="lParam">Указатель на структуру с информацией об устройстве</param>
        /// <param name="frm1"></param>
        private static void ProcessDeviceRemoval(IntPtr lParam, Form1 frm1)
        {
            var header = (DEV_BROADCAST_HDR)Marshal.PtrToStructure(
                lParam, typeof(DEV_BROADCAST_HDR));

            if (header.dbch_devicetype == DBT_DEVTYP_PORT)
            {
                var port = (DEV_BROADCAST_PORT)Marshal.PtrToStructure(
                    lParam, typeof(DEV_BROADCAST_PORT));

                if (IsComPort(port.dbcp_name))
                {
                    string portName = ExtractPortName(port.dbcp_name);

                    //Дополнительные действия при отключении
                    OnComPortDisconnected(portName, frm1);
                }
            }
        }

        #endregion

        #region Вспомогательные методы

        /// <summary>
        /// Проверка является ли устройство COM-портом
        /// </summary>
        /// <param name="deviceName"></param>
        /// <returns></returns>
        private static bool IsComPort(string deviceName)
        {
            return deviceName?.ToUpper().Contains("COM") == true;
        }

        /// <summary>
        /// Извлечение понятного имени порта из полного имени устройства
        /// </summary>
        /// <param name="deviceName"></param>
        /// <returns></returns>
        private static string ExtractPortName(string deviceName)
        {
            //Извлекаем имя порта из полного имени устройства
            if (string.IsNullOrEmpty(deviceName))
                return string.Empty;

            //Ищем последовательность "COM" с цифрами
            var match = System.Text.RegularExpressions.Regex.Match(deviceName, @"COM\d+",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);

            return match.Success ? match.Value : deviceName;
        }

        #endregion

        #region Обработчики событий портов

        /// <summary>
        /// Выполняется при подключении COM-порта
        /// </summary>
        /// <param name="portName"></param>
        /// <param name="frm1"></param>
        protected static void OnComPortConnected(string portName, Form1 frm1)
        {
            Log.Information("Подключено устройство: COM-порт {PortName}", portName);
            if (Port.Port1 != null && !Port.Port1.IsOpen)
            {
                MaterialSnackBar SnackBarMessage = new MaterialSnackBar($"Подключен COM порт: {portName}", 1000, "OK", false);
                SnackBarMessage.Show(frm1);
            }

            AddPortToComboBox(portName, frm1);
        }

        /// <summary>
        /// Выполняется при отключении COM-порта
        /// </summary>
        /// <param name="portName"></param>
        /// <param name="frm1"></param>
        protected static void OnComPortDisconnected(string portName, Form1 frm1)
        {
            Log.Information("Отключено устройство: COM-порт {PortName}", portName);
            if (Port.Port1 != null && !Port.Port1.IsOpen)
            {
                MaterialSnackBar SnackBarMessage = new MaterialSnackBar($"Отключен COM порт: {portName}", 1000, "OK", false);
                SnackBarMessage.Show(frm1);
            }

            ClosePortIfNeeded(portName, frm1);
            RemovePortFromComboBox(portName, frm1);
        }

        #endregion

        #region Методы работы с пользовательским интерфейсом
        /// <summary>
        /// Добавление порта в ComboBox 
        /// </summary>
        private static void AddPortToComboBox(string portName, Form1 frm1)
        {
            if (frm1.mComboBoxPort.InvokeRequired)
            {
                frm1.mComboBoxPort.Invoke(new Action<string, Form1>(AddPortToComboBox), portName, frm1);
                return;
            }

            string cleanName = portName?.Trim('\0', ' ') ?? "";
            if (!string.IsNullOrEmpty(cleanName) && !Port.ContainsPort(frm1, cleanName))
            {
                frm1.mComboBoxPort.Items.Add(cleanName);

                //Автоматически выбираем новый порт, если ничего не выбрано
                if (frm1.mComboBoxPort.SelectedIndex == -1)
                {
                    frm1.mComboBoxPort.SelectedItem = cleanName;
                }
            }
        }

        /// <summary>
        /// Удаление порта из ComboBox
        /// </summary>
        private static void RemovePortFromComboBox(string portName, Form1 frm1)
        {
            if (frm1.mComboBoxPort.InvokeRequired)
            {
                frm1.mComboBoxPort.Invoke(new Action<string, Form1>(RemovePortFromComboBox), portName, frm1);
                return;
            }

            for (int i = frm1.mComboBoxPort.Items.Count - 1; i >= 0; i--)
            {
                if (string.Equals(frm1.mComboBoxPort.Items[i]?.ToString(), portName, StringComparison.OrdinalIgnoreCase))
                {
                    bool wasSelected = frm1.mComboBoxPort.SelectedIndex == i;
                    frm1.mComboBoxPort.Items.RemoveAt(i);
                    if (Port.Port1 != null && !Port.Port1.IsOpen)
                    {
                        frm1.mComboBoxPort.Enabled = true;
                    }
                    if (wasSelected)
                    {
                        frm1.mComboBoxPort.SelectedIndex = frm1.mComboBoxPort.Items.Count > 0 ? 0 : -1;
                    }
                }
            }
        }

        /// <summary>
        /// Закрытие соединения, после его отключения используемого порта
        /// </summary>
        /// <param name="portName"></param>
        /// <param name="frm1"></param>
        private static void ClosePortIfNeeded(string portName, Form1 frm1)
        {
            if (Port.Port1 == null) return;
            if (Port.Port1.IsOpen && string.Equals(Port.Port1.PortName, portName, StringComparison.OrdinalIgnoreCase))
            {
                Port.Port1.Close(); //ClosePort();
                frm1.mButtonPort.Text = "ОТКРЫТЬ";
            }
        }

        #endregion
    }
}
