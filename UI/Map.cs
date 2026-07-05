using System;
using System.Net;
using System.Windows.Forms;
using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms;

namespace MONITOR
{
    internal class Map : Form1
    {
        #region Поля и константы

        private static PointLatLng? lastValidPosition;
        private const float MinCoordinateDelta = 0.00001f;

        #endregion

        #region Инициализация

        /// <summary>
        /// Настройка провайдера карты, масштаб и слой маркеров GMap
        /// </summary>
        internal static void Load(Form1 form1)
        {
            // Настройки для компонента GMap
            form1.gmap.Bearing = 0;
            // Перетаскивание левой кнопки мыши
            form1.gmap.CanDragMap = true;
            // Перетаскивание карты левой кнопкой мыши
            form1.gmap.DragButton = MouseButtons.Left;

            form1.gmap.GrayScaleMode = true;

            // Все маркеры будут показаны
            form1.gmap.MarkersEnabled = true;
            // Максимальное приближение
            form1.gmap.MaxZoom = 18;
            // Минимальное приближение
            form1.gmap.MinZoom = 2;
            // Курсор мыши в центр карты
            form1.gmap.MouseWheelZoomType = MouseWheelZoomType.MousePositionWithoutCenter;

            // Отключение нигативного режима
            form1.gmap.NegativeMode = false;
            // Разрешение полигонов
            form1.gmap.PolygonsEnabled = true;
            // Разрешение маршрутов
            form1.gmap.RoutesEnabled = true;
            // Скрытие внешней сетки карты
            form1.gmap.ShowTileGridLines = false;
            // При загрузке 10-кратное увеличение
            form1.gmap.Zoom = 17;
            // Убрать красный крестик по центру
            form1.gmap.ShowCenter = true; 

            // Чья карта используется
            form1.gmap.MapProvider = GMapProviders.GoogleSatelliteMap;// или YandexSatelliteMap; 
            GMaps.Instance.Mode = AccessMode.ServerOnly;
            form1.gmap.Position = new PointLatLng(0, 0);              // Стартовая точка 

            // Для запросов
            GMapProvider.WebProxy = WebRequest.GetSystemWebProxy();
            GMapProvider.WebProxy.Credentials = CredentialCache.DefaultCredentials;

            GMapOverlay overlay = new GMapOverlay("markers");
            form1.gmap.Overlays.Add(overlay);
        }

        #endregion

        #region Обновление карты

        /// <summary>
        /// Перемещение в центр карты к валидным GPS-координатам при их изменении
        /// </summary>
        internal static void Update(Form1 form1, TelemetryData.Gps dataGps)
        {
            if (!IsValidGps(dataGps))
                return;

            var position = new PointLatLng(dataGps.Latitude, dataGps.Longitude);
            if (lastValidPosition.HasValue
                && Math.Abs(lastValidPosition.Value.Lat - position.Lat) < MinCoordinateDelta
                && Math.Abs(lastValidPosition.Value.Lng - position.Lng) < MinCoordinateDelta)
            {
                return;
            }

            lastValidPosition = position;
            form1.gmap.Position = position;
        }

        /// <summary>
        /// Проверка: координаты находятся в допустимом диапазоне и не являются «пустыми»
        /// </summary>
        private static bool IsValidGps(TelemetryData.Gps dataGps)
        {
            if (float.IsNaN(dataGps.Latitude) || float.IsNaN(dataGps.Longitude))
                return false;

            if (float.IsInfinity(dataGps.Latitude) || float.IsInfinity(dataGps.Longitude))
                return false;

            if (Math.Abs(dataGps.Latitude) < float.Epsilon && Math.Abs(dataGps.Longitude) < float.Epsilon)
                return false;

            if (dataGps.Latitude < -90f || dataGps.Latitude > 90f)
                return false;

            if (dataGps.Longitude < -180f || dataGps.Longitude > 180f)
                return false;

            return true;
        }

        #endregion
    }
}