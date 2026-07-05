using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using LiveChartsCore;
using LiveChartsCore.Defaults;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.VisualElements;
using SkiaSharp;

namespace MONITOR
{
    public class RealTimeChart
    {
        #region Поля и константы

        static SKColor blue = new SKColor(40, 141, 209);
        static SKColor gray = new SKColor(195, 195, 195);
        static SKColor gray1 = new SKColor(90, 90, 90);

        // Цвета для разных серий графика
        private static readonly SKColor[] SeriesColors = new[]
        {
            new SKColor(33, 150, 243),   // Blue
            new SKColor(244, 67, 54),    // Red
            new SKColor(0, 150, 136),    // Lime
            new SKColor(76, 175, 80),    // Green
            new SKColor(156, 39, 176),   // Pink
            new SKColor(255, 152, 0),    // Orange
            new SKColor(205, 220, 57),   // Teal
            new SKColor(103, 58, 183),   // Purple
        };

        public Axis[] XAxes { get; set; }
        public ObservableCollection<Axis> YAxes { get; set; }
        public ObservableCollection<ISeries> Series { get; set; }
        public DrawMarginFrame Frame { get; set; }
        public LabelVisual Title { get; set; }

        private readonly DateTimeAxis timeAxis;

        // Коллекции (словари) для хранения данных по параметрам
        private Dictionary<string, ObservableCollection<DateTimePoint>> parameterValues;
        private Dictionary<string, LineSeries<DateTimePoint>> parameterSeries;
        private Dictionary<string, int> parameterAxisIndex;
        private Dictionary<string, Axis> parameterAxis;

        // Коллекция для хранения данных во время паузы
        private Dictionary<string, ObservableCollection<DateTimePoint>> pausedBuffer = new Dictionary<string, ObservableCollection<DateTimePoint>>();

        private bool isPaused = false;

        static object Sync { get; } = new object();

        static TimeSpan maxTimeRange = TimeSpan.FromSeconds(30);
        static TimeSpan MaxTimeRange
        {
            get => maxTimeRange;
            set => maxTimeRange = value;
        }

        #endregion

        #region Конструктор

        public RealTimeChart()
        {
            parameterValues = new Dictionary<string, ObservableCollection<DateTimePoint>>();
            parameterAxisIndex = new Dictionary<string, int>();
            parameterSeries = new Dictionary<string, LineSeries<DateTimePoint>>();
            parameterAxis = new Dictionary<string, Axis>();

            YAxes = new ObservableCollection<Axis>();
            Series = new ObservableCollection<ISeries>();

            // Ось X - время
            timeAxis = new DateTimeAxis(TimeSpan.FromSeconds(1), Formatter)
            {
                NameTextSize = 13,
                TextSize = 11,
                LabelsPaint = new SolidColorPaint(SKColors.White),
                SeparatorsPaint = new SolidColorPaint { Color = gray.WithAlpha(50), StrokeThickness = 1 },
                SubseparatorsPaint = new SolidColorPaint { Color = gray1.WithAlpha(70), StrokeThickness = 0.5f },
                ZeroPaint = new SolidColorPaint { Color = gray.WithAlpha(50) },
                MinStep = TimeSpan.FromMilliseconds(100).Ticks,
                UnitWidth = TimeSpan.FromSeconds(1).Ticks,
                ForceStepToMin = false,
            };

            XAxes = new Axis[] { timeAxis };

            // Начальная ось Y по умолчанию 
            var yAxis = CreateYAxis("", blue);
            YAxes.Add(yAxis);

            // Рамка графика
            Frame = new DrawMarginFrame
            {
                Fill = new SolidColorPaint(SKColors.Transparent),
                Stroke = new SolidColorPaint(SKColors.White.WithAlpha(50)) { StrokeThickness = 1 }
            };

            // Название графика
            Title = new LabelVisual
            {
                TextSize = 12,
                Padding = new LiveChartsCore.Drawing.Padding(15),
                Paint = new SolidColorPaint(SKColors.White),
            };
        }

        #endregion

        #region Форматирование

        /// <summary>
        /// Формат времени для соответствующей оси
        /// </summary>
        private static string Formatter(DateTime date)
        {
            var timeDiff = DateTime.Now - date;
            return (timeDiff.TotalSeconds < 1) ? "now" : $"{date.ToString("HH:mm:ss.ff")}";
        }

        #endregion

        #region Видимость параметров

        /// <summary>
        /// Установка отображения серии по индексу 
        /// </summary>
        /// <param name="axisIndex"></param>
        internal void VisibilityChartIndex(int axisIndex, bool isVisible)
        {
            YAxes[axisIndex].IsVisible = isVisible;
            Series[axisIndex].IsVisible = isVisible;
        }

        /// <summary>
        /// Установка отображения серии по названию параметра  
        /// </summary>
        /// <param name="paramName"></param>
        internal void VisibilityChartNameParameter(string paramName, bool isVisible)
        {
            parameterAxis[paramName].IsVisible = isVisible;
            parameterSeries[paramName].IsVisible = isVisible;
        }

        /// <summary>
        /// Установка видимости параметра (серии и оси)
        /// </summary>
        /// <param name="paramName">Название параметра</param>
        /// <param name="isVisible">Видимость</param>
        public void SetParameterVisibility(string paramName, bool isVisible)
        {
            //Если параметр не существует и его нужно сделать видимым - создаем его
            if (isVisible && !parameterValues.ContainsKey(paramName))
            {
                AddParameter(paramName);
            }

            //Управление видимостью серии и оси (если в коллекции parameterAxis существует указанный ключ)
            if (parameterAxis.ContainsKey(paramName) && parameterSeries.ContainsKey(paramName))
            {
                VisibilityChartNameParameter(paramName, isVisible);
            }

        }

        /// <summary>
        /// Получение текущего состояния видимости параметра
        /// </summary>
        /// <param name="paramName">Название параметра</param>
        /// <returns>Состояние видимости</returns>
        public bool GetParameterVisibility(string paramName)
        {
            if (parameterSeries.ContainsKey(paramName))
            {
                return parameterSeries[paramName].IsVisible;
            }
            return false;
        }

        #endregion

        #region Создание осей и серий

        /// <summary>
        /// Создание оси Y при добавлении нового параметра 
        /// </summary>
        /// <param name="name"> название параметра </param>
        /// <param name="color"> цвет параметра </param>
        /// <returns></returns>
        private Axis CreateYAxis(string name, SKColor color)
        {
            return new Axis
            {
                Name = name,
                NameTextSize = 11,
                TextSize = 9,
                NamePaint = new SolidColorPaint(color),
                Labeler = value => value.ToString("0.000"),
                LabelsPaint = new SolidColorPaint(SKColors.White),
                SeparatorsPaint = new SolidColorPaint { Color = gray.WithAlpha(50), StrokeThickness = 1 },
                SubseparatorsPaint = new SolidColorPaint { Color = gray1.WithAlpha(70), StrokeThickness = 0.5f },
                ZeroPaint = new SolidColorPaint { Color = gray.WithAlpha(50) },
                MinLimit = null,
                MaxLimit = null,
            };
        }

        /// <summary>
        /// Создание серии при добавлении нового параметра 
        /// </summary>
        /// <param name="values"> значение параметра </param>
        /// <param name="color"> цвет параметра </param>
        /// <param name="axisIndex"> индекс параметра </param>
        /// <param name="seriesName"> название параметра </param>
        /// <returns></returns>
        private LineSeries<DateTimePoint> CreateSeries(ObservableCollection<DateTimePoint> values, SKColor color, int axisIndex, string seriesName)
        {
            return new LineSeries<DateTimePoint>
            {
                Name = seriesName,
                Fill = null,
                Values = values,
                GeometrySize = 2,
                GeometryFill = new SolidColorPaint(color),
                GeometryStroke = new SolidColorPaint(color, 1),
                Stroke = new SolidColorPaint(color) { StrokeCap = SKStrokeCap.Round, StrokeThickness = 1 },
                AnimationsSpeed = TimeSpan.FromMilliseconds(1000),
                LineSmoothness = 0,
                ScalesYAt = axisIndex
            };
        }

        #endregion

        #region Управление параметрами

        /// <summary>
        /// Установка минимального и максимального значения для оси Y параметра
        /// </summary>
        /// <param name="paramName">Название параметра</param>
        /// <param name="minLimit">Минимальное значение (null для авто)</param>
        /// <param name="maxLimit">Максимальное значение (null для авто)</param>
        public void SetAxisLimits(string paramName, double? minLimit, double? maxLimit)
        {
            lock (Sync)
            {
                if (parameterAxis.ContainsKey(paramName))
                {
                    var axis = parameterAxis[paramName];
                    axis.MinLimit = minLimit;
                    axis.MaxLimit = maxLimit;
                }
            }
        }

        /// <summary>
        /// Добавление нового параметра для отрисовки
        /// </summary>
        /// <param name="paramName"> название параметра </param>
        public void AddParameter(string paramName)
        {
            lock (Sync)
            {
                if (parameterValues.ContainsKey(paramName)) return;

                //Определение индекса для новой оси
                int axisIndex = parameterValues.Count;

                //Создаем коллекцию значений для параметра
                var values = new ObservableCollection<DateTimePoint>();
                parameterValues[paramName] = values;

                //Создаем ось Y с названием параметра
                var color = SeriesColors[axisIndex % SeriesColors.Length];
                var axis = CreateYAxis(paramName, color);
                parameterAxis[paramName] = axis;
                parameterAxisIndex[paramName] = axisIndex;

                //Создаем серию 
                var seriesItem = CreateSeries(values, color, axisIndex, paramName);
                parameterSeries[paramName] = seriesItem;

                //Обновляем коллекции осей и серий
                UpdateCollections();
            }
        }

        /// <summary>
        ///  Удаление параметра
        /// </summary>
        /// <param name="paramName"> название параметра </param>
        public void RemoveParameter(string paramName)
        {
            lock (Sync)
            {
                if (!parameterValues.ContainsKey(paramName)) return;

                //Удаляем данные параметра
                parameterValues.Remove(paramName);
                parameterAxis.Remove(paramName);
                parameterSeries.Remove(paramName);
                parameterAxisIndex.Remove(paramName);

                //Обновляем коллекции
                UpdateCollections();
            }
        }

        /// <summary>
        /// Удаление всех параметров из отрисовки
        /// </summary>
        private void RemoveAllParameters()
        {
            lock (Sync)
            {
                //Получаем список всех имен параметров
                var allParamNames = parameterValues.Keys.ToList();

                //Удаляем каждый параметр
                foreach (var paramName in allParamNames)
                {
                    RemoveParameter(paramName);
                }
            }
        }

        /// <summary>
        /// Обновление коллекций осей и серий
        /// </summary>
        private void UpdateCollections()
        {
            //Очищаем текущие коллекции
            YAxes.Clear();
            Series.Clear();

            //Сортируем параметры по индексу оси и добавляем в коллекции
            foreach (var paramName in parameterValues.Keys.OrderBy(k => parameterAxisIndex[k]))
            {
                if (parameterAxis.ContainsKey(paramName))
                    YAxes.Add(parameterAxis[paramName]);

                if (parameterSeries.ContainsKey(paramName))
                    Series.Add(parameterSeries[paramName]);
            }
        }

        #endregion

        #region Данные графика

        /// <summary>
        /// Добавление точки данных для конкретного параметра
        /// </summary>
        /// <param name="paramName"> название параметра </param>
        /// <param name="value"> значение параметра </param>
        public void AddChartPoint(string paramName, double value)
        {
            lock (Sync)
            {
                //Если параметр не существует - создаем его
                if (!parameterValues.ContainsKey(paramName))
                {
                    AddParameter(paramName);
                }

                var now = DateTime.Now;
                var point = new DateTimePoint(now, value);

                if (isPaused)
                {
                    //В режиме паузы накапливаем точки в буфере
                    if (!pausedBuffer.ContainsKey(paramName))
                    {
                        pausedBuffer[paramName] = new ObservableCollection<DateTimePoint>();
                    }
                    pausedBuffer[paramName].Add(point);
                }
                else
                {
                    //В обычном режиме добавляем точку напрямую
                    AddPointToChart(paramName, point);

                    var values = parameterValues[paramName];
                    var minAllowedTime = now - maxTimeRange;

                    //Ограничение по времени - удаляем старые точки
                    while (values.Count > 0 && values[0].DateTime < minAllowedTime)
                        values.RemoveAt(0);
                }
            }
        }

        /// <summary>
        /// Добавление точки на график
        /// </summary>
        private void AddPointToChart(string paramName, DateTimePoint point)
        {
            if (parameterValues.ContainsKey(paramName))
            {
                parameterValues[paramName].Add(point);
            }
        }              

        /// <summary>
        /// Генерация уникального имени файла при сохранении графика
        /// </summary>
        /// <param name="directory"></param>
        /// <param name="baseName"></param>
        /// <param name="extension"></param>
        /// <returns></returns>
        internal static string GetUniqueFile(string directory, string baseName, string extension)
        {
            string fullPath = Path.Combine(directory, baseName + extension);
            int count = 1; //Счётчик копий

            //Если файл уже существует по указанному пути, создаём новое имя файла
            while (File.Exists(fullPath))
            {
                fullPath = Path.Combine(directory, $"{baseName} ({count}){extension}");
                count++;
            }
            return fullPath;
        }

        #endregion

        #region Пауза и сброс

        /// <summary>
        /// Остановка отрисовки графика
        /// </summary>
        public void PauseChart()
        {
            isPaused = true;

            pausedBuffer.Clear();
        }

        /// <summary>
        /// Запуск отрисовки графика
        /// </summary>
        public void ResumeChart()
        {
            isPaused = false;

            foreach (var paramName in pausedBuffer.Keys)
            {
                var buffer = pausedBuffer[paramName];
                for (int i = 0; i < buffer.Count; i++)
                {
                    var point = buffer[i];
                    AddPointToChart(paramName, point);
                }
            }

            //Очищаем буфер
            pausedBuffer.Clear();

            //Применяем ограничение по времени ко всем параметрам
            var now = DateTime.Now;
            var minAllowedTime = now - maxTimeRange;

            foreach (var values in parameterValues.Values)
            {
                while (values.Count > 0 && values[0].DateTime < minAllowedTime)
                    values.RemoveAt(0);
            }
        }

        /// <summary>
        /// Сброс данных 
        /// </summary>
        public void ClearData()
        {
            lock (Sync)
            {
                //Очищаем все данные параметров
                foreach (var values in parameterValues.Values)
                {
                    values.Clear();
                }

                pausedBuffer.Clear();
            }
        }

        /// <summary>
        /// Сброс всех данных и параметров
        /// </summary>
        public void ClearAllData()
        {
            lock (Sync)
            {
                ClearData();
                RemoveAllParameters();

                UpdateCollections();
            }
        }

        #endregion
    }
}