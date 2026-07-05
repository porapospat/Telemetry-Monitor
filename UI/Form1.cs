using MaterialSkin;
using MaterialSkin.Controls;
using Serilog;
using System;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace MONITOR
{
    public partial class Form1 : MaterialForm
    {
        #region Поля и константы

        private readonly MaterialSkinManager materialSkinManager;
        private BatteryIconHelper batteryIconHelper;

        private static RealTimeChart accelerometerChart;
        private static RealTimeChart gyroscopeChart;

        public MaterialToolStripMenuItem MenuItem1 = new MaterialToolStripMenuItem { Text = "График", AutoSize = true };
        public MaterialContextMenuStrip contextMenuStrip = new MaterialContextMenuStrip();

        private double pitchAngle;
        private double rollAngle;
        private int heading;

        private readonly Bitmap bmpHorizonBackground = new Bitmap(Properties.Resources.Horizon_Background);
        private readonly Bitmap bmpHorizonBall = new Bitmap(Properties.Resources.Horizon_GroundSky);
        private readonly Bitmap bmpAircraftSymbol = new Bitmap(Properties.Resources.Maquette_Avion);
        private readonly Bitmap bmpHeadingWheel = new Bitmap(Properties.Resources.HeadingWeel);
        private readonly Bitmap bmpHeadingAircraft = new Bitmap(Properties.Resources.HeadingIndicator_Aircraft);

        private bool instrumentTransparencyPrepared;

        #endregion

        #region Конструктор и инициализация

        /// <summary>
        /// Конструктор главной формы: UI, графики, логирование и контекстное меню
        /// </summary>
        public Form1()
        {
            InitializeComponent();

            materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.EnforceBackcolorOnAllComponents = true;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.DARK;
            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.BlueGrey700,
                Primary.BlueGrey900,
                Primary.BlueGrey400,
                Accent.LightBlue200,
                TextShade.WHITE);

            InitializeCharts();
            InitializeLogging();
            InitializeContextMenu();
        }

        /// <summary>
        /// Инициализация и привязка графиков акселерометра и гироскопа к элементам формы
        /// </summary>
        private void InitializeCharts()
        {
            accelerometerChart = new RealTimeChart();
            gyroscopeChart = new RealTimeChart();

            AChart.Series = accelerometerChart.Series;
            AChart.XAxes = accelerometerChart.XAxes;
            AChart.YAxes = accelerometerChart.YAxes;
            accelerometerChart.Title.Text = "Акселерометр";
            AChart.Title = accelerometerChart.Title;
            AChart.DrawMarginFrame = accelerometerChart.Frame;

            GChart.Series = gyroscopeChart.Series;
            GChart.XAxes = gyroscopeChart.XAxes;
            GChart.YAxes = gyroscopeChart.YAxes;
            gyroscopeChart.Title.Text = "Гироскоп";
            GChart.Title = gyroscopeChart.Title;
            GChart.DrawMarginFrame = gyroscopeChart.Frame;

            SetupAccelerometerChart();
            SetupGyroscopeChart();
        }

        /// <summary>
        /// Настройка Serilog: запись логов в файл logs/logMPU.txt с почасовой ротацией
        /// </summary>
        private void InitializeLogging()
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.File(
                    "logs/logMPU.txt",
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff }{Message:lj}{NewLine}{Exception}",
                    rollingInterval: RollingInterval.Hour)
                .CreateLogger();

            Log.Information("Старт приложения");
        }

        /// <summary>
        /// Создание контекстного меню ListView для переключения видимости параметров на графиках
        /// </summary>
        private void InitializeContextMenu()
        {
            mListViewData.MouseDown += mListViewData_MouseDown;
            contextMenuStrip.Items.Add(MenuItem1);
            MenuItem1.Click += MenuItem1_Clic;
        }

        /// <summary>
        /// Загрузка формы: инициализация батареи, порта, таблицы данных и карты
        /// </summary>
        private void Form1_Load(object sender, EventArgs e)
        {
            InitBatterySocEstimator();
            InitBatteryIcons();
            Port.Init(this);
            Print.Init(this);
            UpdateBatterySocDisplay(TelemetryParser.Battery);
        }

        /// <summary>
        /// Логирование и освобождение ресурсов при закрытии формы
        /// </summary>
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Log.Information("Завершение работы приложения");

            if (Port.Port1 != null && Port.Port1.IsOpen)
            {
                Log.Information("Порт {PortName} закрыт при выходе", Port.Port1.PortName);
            }

            Port.Shutdown();
            batteryIconHelper?.Dispose();
            batteryIconHelper = null;
        }

        /// <summary>
        /// Передача системных сообщений в монитор COM-портов
        /// </summary>
        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            ComPortMonitor.WndProc(ref m, this);
        }

        #endregion

        #region Графики

        /// <summary>
        /// Настройка серий графика акселерометра (Ax, Ay, Az)
        /// </summary>
        private void SetupAccelerometerChart()
        {
            accelerometerChart.AddParameter("Ax");
            accelerometerChart.AddParameter("Ay");
            accelerometerChart.AddParameter("Az");

            accelerometerChart.SetParameterVisibility("Ax", true);
            accelerometerChart.SetParameterVisibility("Ay", true);
            accelerometerChart.SetParameterVisibility("Az", true);
        }

        /// <summary>
        /// Настройка серий графика гироскопа (Gx, Gy, Gz)
        /// </summary>
        private void SetupGyroscopeChart()
        {
            gyroscopeChart.AddParameter("Gx");
            gyroscopeChart.AddParameter("Gy");
            gyroscopeChart.AddParameter("Gz");

            gyroscopeChart.SetParameterVisibility("Gx", true);
            gyroscopeChart.SetParameterVisibility("Gy", true);
            gyroscopeChart.SetParameterVisibility("Gz", true);
        }

        /// <summary>
        /// Добавление текущих значений IMU на графики в реальном времени
        /// </summary>
        private void UpdateCharts()
        {
            accelerometerChart.AddChartPoint("Ax", TelemetryParser.Imu.Ax);
            accelerometerChart.AddChartPoint("Ay", TelemetryParser.Imu.Ay);
            accelerometerChart.AddChartPoint("Az", TelemetryParser.Imu.Az);

            gyroscopeChart.AddChartPoint("Gx", TelemetryParser.Imu.Gx);
            gyroscopeChart.AddChartPoint("Gy", TelemetryParser.Imu.Gy);
            gyroscopeChart.AddChartPoint("Gz", TelemetryParser.Imu.Gz);
        }

        /// <summary>
        /// Возобновление отрисовки графиков
        /// </summary>
        private void RunButton_Click(object sender, EventArgs e)
        {
            accelerometerChart.ResumeChart();
            gyroscopeChart.ResumeChart();
            PauseButton.Text = "Остановить отрисовку";
            Log.Information("Отрисовка графиков возобновлена");
            ShowSnackBar("Отрисовка графиков возобновлена");
        }

        /// <summary>
        /// Остановка отрисовки графиков
        /// </summary>
        private void PauseButton_Click(object sender, EventArgs e)
        {
            accelerometerChart.PauseChart();
            gyroscopeChart.PauseChart();
            PauseButton.Text = "Запустить отрисовку";
            Log.Information("Отрисовка графиков приостановлена");
            ShowSnackBar("Отрисовка графиков приостановлена");
        }

        /// <summary>
        /// Очищение данных на графиках
        /// </summary>
        private void DeleteButton_Click(object sender, EventArgs e)
        {
            accelerometerChart.ClearData();
            gyroscopeChart.ClearData();
            Log.Information("Данные с графиков удалены");
            ShowSnackBar("Данные с графиков удалены");
        }

        /// <summary>
        /// Переключение видимости параметра на графиках из контекстного меню ListView
        /// </summary>
        private void MenuItem1_Clic(object sender, EventArgs e)
        {
            var focusedItem = mListViewData.FocusedItem;
            if (focusedItem == null)
                return;

            string paramName = GetParameterNameByIndex(focusedItem.Index);
            if (!string.IsNullOrEmpty(paramName))
            {
                ToggleParameterVisibility(paramName, focusedItem.Index);
            }
        }

        /// <summary>
        /// Возвращенеи имеини параметра графика по индексу строки в ListView
        /// </summary>
        private static string GetParameterNameByIndex(int index)
        {
            switch (index)
            {
                case 6: return "Gx";
                case 7: return "Gy";
                case 8: return "Gz";
                case 9: return "Ax";
                case 10: return "Ay";
                case 11: return "Az";
                default: return null;
            }
            
        }

        /// <summary>
        /// Переключение видимости параметра на соответствующем графике
        /// </summary>
        private void ToggleParameterVisibility(string paramName, int listIndex)
        {
            bool isVisible;

            if (paramName.StartsWith("A"))
            {
                isVisible = accelerometerChart.GetParameterVisibility(paramName);
                accelerometerChart.SetParameterVisibility(paramName, !isVisible);
            }
            else if (paramName.StartsWith("G"))
            {
                isVisible = gyroscopeChart.GetParameterVisibility(paramName);
                gyroscopeChart.SetParameterVisibility(paramName, !isVisible);
            }
            else
            {
                return;
            }

            UpdateParameterVisualState(listIndex, !isVisible);
            Print.SetParameterVisibility(listIndex, !isVisible);
        }

        /// <summary>
        /// Обновление цвета строки параметра в ListView в зависимости от видимости на графике
        /// </summary>
        private void UpdateParameterVisualState(int index, bool isVisible)
        {
            var item = mListViewData.Items[index];
            if (isVisible)
            {
                item.ForeColor = SystemColors.WindowText;
                item.BackColor = SystemColors.Window;
            }
            else
            {
                item.ForeColor = Color.Gray;
                item.BackColor = Color.LightGray;
            }
        }

        /// <summary>
        /// Показ контекстного меню графика при правом клике по параметру IMU
        /// </summary>
        private void mListViewData_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right)
                return;

            var hitTest = mListViewData.HitTest(e.Location);
            if (hitTest.Item == null)
                return;

            mListViewData.FocusedItem = hitTest.Item;
            Print.StripMenuShow(this);
        }

        #endregion

        #region COM-порт

        /// <summary>
        /// Открытие/закрытие выбранного COM-порта
        /// </summary>
        private void mButtonPort_Click(object sender, EventArgs e)
        {
            switch (Port.Open(mComboBoxPort.Text))
            {
                case 0:
                    mButtonPort.Text = "ОТКРЫТЬ";
                    Log.Information("Порт {PortName} закрыт", Port.Port1.PortName);
                    ShowSnackBar($"Порт {Port.Port1.PortName} закрыт");
                    break;

                case 1:
                    mButtonPort.Text = "ЗАКРЫТЬ";
                    Log.Information("Порт {PortName} открыт, скорость {BaudRate}", Port.Port1.PortName, Port.Port1.BaudRate);
                    ShowSnackBar($"Порт {Port.Port1.PortName} открыт");
                    break;

                case 2:
                    string errMsg = string.IsNullOrEmpty(mComboBoxPort.Text)
                        ? "Выберите порт из списка"
                        : $"Порт {mComboBoxPort.Text} невозможно открыть!";
                    Log.Warning("Ошибка открытия порта: {Message}", errMsg);
                    ShowSnackBar(errMsg);
                    break;
            }
        }

        #endregion

        #region Обновление UI

        /// <summary>
        /// Периодическое обновление таблицы, индикаторов, карты и графиков
        /// </summary>
        private void timer1_Tick(object sender, EventArgs e)
        {
            TelemetryParser.Snapshot(
                out TelemetryData.Imu dataSnapshot,
                out TelemetryData.Gps gpsSnapshot,
                out TelemetryData.Battery batterySnapshot);

            Print.SetValue(this);
            UpdateBatterySocDisplay(batterySnapshot);
            SetAttitudeIndicatorParameters(dataSnapshot.Y, dataSnapshot.X);
            SetHeadingIndicatorParameters(NormalizeHeading(dataSnapshot.Z));
            Map.Update(this, gpsSnapshot);
            UpdateCharts();
        }

        /// <summary>
        /// Привод угла курса к диапазону 0–359 градусов
        /// </summary>
        private static int NormalizeHeading(float yaw)
        {
            int heading = (int)Math.Round(yaw);
            return heading >= 0 ? heading : heading + 360;
        }

        /// <summary>
        /// Инициализация карты GMap при загрузке элемента управления
        /// </summary>
        private void gmap_Load(object sender, EventArgs e)
        {
            Map.Load(this);
        }

        #endregion

        #region Батарея

        /// <summary>
        /// Загрузка иконки уровня заряда батареи из каталога assets/battery
        /// </summary>
        private void InitBatteryIcons()
        {
            batteryIconHelper = new BatteryIconHelper();
            if (!batteryIconHelper.LoadFromDirectory(AppPaths.BatteryAssetsDirectory))
            {
                Log.Warning("Не удалось загрузить иконки заряда из {ImageDir}", AppPaths.BatteryAssetsDirectory);
            }
        }

        /// <summary>
        /// Чтение параметров аккумулятора из App.config и сброс оценки SOC
        /// </summary>
        private static void InitBatterySocEstimator()
        {
            TelemetryParser.BatterySoc.CapacityMah = ReadAppSettingFloat("BatteryCapacityMah", 10000f);
            TelemetryParser.BatterySoc.VoltageFullV = ReadAppSettingFloat("BatteryVoltageFullV", 4.2f);
            TelemetryParser.BatterySoc.VoltageEmptyV = ReadAppSettingFloat("BatteryVoltageEmptyV", 3.0f);
            TelemetryParser.BatterySoc.ResetToFull();
        }

        /// <summary>
        /// Чтение числового параметра из App.config с запасным значением по умолчанию
        /// </summary>
        private static float ReadAppSettingFloat(string key, float defaultValue)
        {
            string raw = ConfigurationManager.AppSettings[key];
            if (string.IsNullOrWhiteSpace(raw))
                return defaultValue;

            return float.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out float value)
                ? value
                : defaultValue;
        }

        /// <summary>
        /// Обновление текстового поля и иконки уровня заряда батареи
        /// </summary>
        private void UpdateBatterySocDisplay(TelemetryData.Battery batteryData)
        {
            string socText = string.Format(CultureInfo.InvariantCulture, "{0:F1}%", batteryData.Soc);

            if (TextBox.Text != socText)
            {
                TextBox.Text = socText;
            }

            batteryIconHelper?.UpdatePictureBox(pictureBoxBattery, batteryData.Soc);
        }

        #endregion

        #region Авиационные индикаторы

        /// <summary>
        /// Однократная подготовка прозрачности спрайтов авиационных индикаторов
        /// </summary>
        private void EnsureInstrumentTransparencyPrepared()
        {
            if (instrumentTransparencyPrepared)
                return;

            bmpHorizonBackground.MakeTransparent(Color.Yellow);
            bmpAircraftSymbol.MakeTransparent(Color.Yellow);
            bmpHeadingWheel.MakeTransparent(Color.Yellow);
            bmpHeadingAircraft.MakeTransparent(Color.Yellow);
            instrumentTransparencyPrepared = true;
        }

        /// <summary>
        /// Отрисовка авиагоризонта ( для отбражения крена и тангажа )
        /// </summary>
        private void pictureBox2_Paint(object sender, PaintEventArgs e)
        {
            var ptBall = new Point(25, -210);
            var ptRotation = new Point(150, 150);
            float scale = (float)pictureBox2.Width / bmpHorizonBackground.Width;

            EnsureInstrumentTransparencyPrepared();

            InstrumentControl.RotateAndTranslate(
                e, bmpHorizonBall, rollAngle, 0, ptBall, (int)(4 * pitchAngle), ptRotation, scale);

            using (var maskPen = new Pen(pictureBox2.BackColor, 30 * scale))
            {
                e.Graphics.DrawRectangle(maskPen, 0, 0, bmpHorizonBackground.Width * scale, bmpHorizonBackground.Height * scale);
            }

            e.Graphics.DrawImage(
                bmpHorizonBackground, 0, 0, bmpHorizonBackground.Width * scale, bmpHorizonBackground.Height * scale);

            e.Graphics.DrawImage(
                bmpAircraftSymbol,
                (float)((0.5 * bmpHorizonBackground.Width - 0.5 * bmpAircraftSymbol.Width) * scale),
                (float)((0.5 * bmpHorizonBackground.Height - 0.5 * bmpAircraftSymbol.Height) * scale),
                bmpAircraftSymbol.Width * scale,
                bmpAircraftSymbol.Height * scale);
        }

        /// <summary>
        /// Задание углов тангажа и крена для авиагоризонта
        /// </summary>
        public void SetAttitudeIndicatorParameters(double aircraftPitchAngle, double aircraftRollAngle)
        {
            pitchAngle = aircraftPitchAngle;
            rollAngle = aircraftRollAngle * Math.PI / 180;
            pictureBox2.Refresh();
        }

        /// <summary>
        /// Отрисовка индикатора курса 
        /// </summary>
        private void pictureBox3_Paint(object sender, PaintEventArgs e)
        {
            var ptRotation = new Point(150, 150);
            var ptAircraft = new Point(73, 41);
            var ptHeadingWheel = new Point(13, 13);

            EnsureInstrumentTransparencyPrepared();

            double wheelAngle = InstrumentControl.InterpolPhyToAngle(heading, 0, 360, 360, 0);
            float scale = (float)pictureBox3.Width / bmpHorizonBackground.Width;

            using (var maskPen = new Pen(pictureBox3.BackColor, 30 * scale))
            {
                e.Graphics.DrawRectangle(maskPen, 0, 0, bmpHorizonBackground.Width * scale, bmpHorizonBackground.Height * scale);
            }

            e.Graphics.DrawImage(
                bmpHorizonBackground, 0, 0, bmpHorizonBackground.Width * scale, bmpHorizonBackground.Height * scale);

            InstrumentControl.RotateImage(e, bmpHeadingWheel, wheelAngle, ptHeadingWheel, ptRotation, scale);

            e.Graphics.DrawImage(
                bmpHeadingAircraft,
                (int)(ptAircraft.X * scale),
                (int)(ptAircraft.Y * scale),
                bmpHeadingAircraft.Width * scale,
                bmpHeadingAircraft.Height * scale);
        }

        /// <summary>
        /// Задание курса аппарата для индикатора курса в градусах
        /// </summary>
        public void SetHeadingIndicatorParameters(int aircraftHeading)
        {
            heading = aircraftHeading;
            pictureBox3.Refresh();
        }

        #endregion

        #region Файлы и скриншоты

        /// <summary>
        /// Сохранение скриншота текущего окна в папке screenshots
        /// </summary>
        private void SaveButton_Click(object sender, EventArgs e)
        {
            string screenshotsDir = AppPaths.EnsureScreenshotsDirectory();
            string fileName = $"screen_{DateTime.Now:yyyyMMddHHmmss}.png";
            string filePath = Path.Combine(screenshotsDir, fileName);

            using (var bmp = new Bitmap(Width, Height))
            {
                DrawToBitmap(bmp, new Rectangle(0, 0, Width, Height));
                bmp.Save(filePath, ImageFormat.Png);
            }

            Log.Information("Скриншот сохранён: {FileName} в {Directory}", fileName, screenshotsDir);
            ShowSnackBar($"Скриншот сохранён: {fileName}");
            Process.Start("explorer.exe", screenshotsDir);
        }

        /// <summary>
        /// Открытие папки screenshots со скриншотами приложения
        /// </summary>
        private void OpenButton_Click(object sender, EventArgs e)
        {
            Process.Start("explorer.exe", AppPaths.EnsureScreenshotsDirectory());
        }

        #endregion

        #region Вспомогательные методы UI

        /// <summary>
        /// Всплывающее уведомление от MaterialSnackBar с заданным текстом
        /// </summary>
        private void ShowSnackBar(string message, int durationMs = 2000)
        {
            new MaterialSnackBar(message, durationMs, "OK", false).Show(this);
        }

        #endregion
    }
}
