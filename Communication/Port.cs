using MONITOR.Communication.Protocol;
using Serilog;
using System;
using System.IO.Ports;
using System.Linq;
using System.Windows.Forms;

namespace MONITOR
{
    internal class Port : Form1
    {
        #region Поля

        public static SerialPort Port1;
        private static readonly FrameParser FrameParser = new FrameParser();

        #endregion

        #region Инициализация

        /// <summary>
        /// Инициализация SerialPort и заполняет список доступных COM-портов
        /// </summary>
        internal static void Init(Form1 frm1)
        {
            Port1 = new SerialPort();
            frm1.mComboBoxPort.Items.Clear();

            string[] ports = SerialPort.GetPortNames();
            if (ports == null || ports.Length == 0)
            {
                Log.Warning("COM-порты не обнаружены");
                return;
            }

            foreach (string port in ports)
            {
                string cleanName = port.Trim('\0', ' ');
                if (!string.IsNullOrEmpty(cleanName) && !ContainsPort(frm1, cleanName))
                {
                    frm1.mComboBoxPort.Items.Add(cleanName);
                }
            }

            if (frm1.mComboBoxPort.Items.Count > 0)
            {
                frm1.mComboBoxPort.SelectedIndex = 0;
                Log.Debug("Найдено {Count} портов ({Ports})", frm1.mComboBoxPort.Items.Count, string.Join(", ", frm1.mComboBoxPort.Items.Cast<object>().Select(x => x.ToString())));
            }
            else
            {
                Log.Warning("COM-порты не обнаружены");
            }
        }

        /// <summary>
        /// Проверка наличия порта в списке ComboBox
        /// </summary>
        internal static bool ContainsPort(Form1 frm1, string portName)
        {
            if (frm1?.mComboBoxPort?.Items == null || string.IsNullOrEmpty(portName))
                return false;

            foreach (var item in frm1.mComboBoxPort.Items)
            {
                if (string.Equals(item?.ToString(), portName, StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }

        #endregion

        #region Управление портом

        /// <summary>
        /// Открытие/закрытие COM-порта
        /// </summary>
        /// <returns>0 — закрыт, 1 — открыт, 2 — ошибка</returns>
        internal static int Open(string portName)
        {
            if (Port1 == null)
                return 2;

            if (string.IsNullOrEmpty(portName))
                return 2;

            if (Port1.IsOpen)
            {
                Port1.Close();
                FrameParser.Reset();
                return 0;
            }

            if (portName != "")
            {
                Port1.PortName = portName;
                Port1.BaudRate = 9600;
                Port1.DataBits = 8;
                Port1.StopBits = StopBits.One;
                Port1.Parity = Parity.None;

                Port1.DataReceived -= Port1_ReceivedMSG;
                Port1.DataReceived += Port1_ReceivedMSG;
            }

            try
            {
                Port1.Open();
                FrameParser.Reset();
                return 1;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Ошибка открытия порта {PortName}", portName);
                return 2;
            }
        }

        /// <summary>
        /// Безопасно отписывается от событий, закрывает и освобождает COM-порт
        /// </summary>
        internal static void Shutdown()
        {
            if (Port1 == null)
                return;

            try
            {
                Port1.DataReceived -= Port1_ReceivedMSG;
            }
            catch
            {
                // Ignore: handler may already be detached
            }

            try
            {
                if (Port1.IsOpen)
                    Port1.Close();
            }
            catch (Exception ex)
            {
                Log.Warning(ex, "Ошибка закрытия порта при завершении");
            }
            finally
            {
                Port1.Dispose();
                Port1 = null;
                FrameParser.Reset();
            }
        }

        #endregion

        #region Приём и отправка

        /// <summary>
        /// Приём байтов из COM-порта и передача собранных кадров в парсер телеметрии.
        /// </summary>
        private static void Port1_ReceivedMSG(object sender, SerialDataReceivedEventArgs e)
        {
            Form1 frm1 = (Form1)Application.OpenForms["Form1"];

            try
            {
                while (Port1.BytesToRead > 0)
                {
                    byte ch = Convert.ToByte(Port1.ReadByte());

                    if (FrameParser.TryProcessByte(ch, out ProtocolMessage message) && frm1 != null)
                    {
                        TelemetryParser.Parse(message);
                    }
                }
            }
            catch (InvalidOperationException)
            {
                return;
            }
        }

        /// <summary>
        /// Отправка сообщения по протоколу: [0x7E][0x7B][ID][LEN][DATA...][CRC16]
        /// </summary>
        internal static void SendMSG(byte id, byte[] data)
        {
            if (Port1 == null || !Port1.IsOpen)
                return;

            byte[] packet = FrameBuilder.Build(id, data);
            Port1.Write(packet, 0, packet.Length);
            Log.Debug("Отправлена команда: ID=0x{Id:X2}, LEN={Len}", id, data?.Length ?? 0);
        }

        #endregion
    }
}
