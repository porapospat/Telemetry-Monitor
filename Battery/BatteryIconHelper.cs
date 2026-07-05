using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace MONITOR
{
    /// <summary>
    /// Загрузка иконок заряда (0 / 25 / 50 / 75 / 100 %) из каталога assets/battery
    /// </summary>
    public sealed class BatteryIconHelper : IDisposable
    {
        #region Поля и константы

        private static readonly string[] IconFileNames =
        {
            "0%.bmp",
            "25%.bmp",
            "50%.bmp",
            "75%.bmp",
            "100%.bmp"
        };

        private static readonly float[] SocIconThresholds = { 12.5f, 37.5f, 62.5f, 87.5f };

        private const int WhiteThreshold = 240;

        private readonly Image[] icons = new Image[IconFileNames.Length];
        private int lastIndex = -1;

        public bool IsLoaded { get; private set; }

        #endregion

        #region Загрузка иконок

        /// <summary>
        /// Загружает все иконки заряда из указанной папки
        /// </summary>
        /// <param name="imageDirectory"> каталог с BMP-иконками заряда </param>
        /// <returns> статус загрузки </returns>
        public bool LoadFromDirectory(string imageDirectory)
        {
            DisposeImages();
            IsLoaded = false;
            lastIndex = -1;

            if (string.IsNullOrWhiteSpace(imageDirectory) || !Directory.Exists(imageDirectory))
                return false;

            bool allLoaded = true;
            for (int i = 0; i < IconFileNames.Length; i++)
            {
                string path = Path.Combine(imageDirectory, IconFileNames[i]);
                if (!File.Exists(path))
                {
                    allLoaded = false;
                    continue;
                }

                icons[i] = LoadIconWithTransparentBackground(path);
            }

            IsLoaded = allLoaded;
            return IsLoaded;
        }

        /// <summary>
        /// Загрузка BMP и смена белого/светлого фона на прозрачный
        /// </summary>
        /// <param name="path"></param>
        /// <returns> иконка с прозрачным фоном </returns>
        private static Bitmap LoadIconWithTransparentBackground(string path)
        {
            using (var source = new Bitmap(path))
            {
                var result = new Bitmap(source.Width, source.Height, PixelFormat.Format32bppArgb);

                for (int y = 0; y < source.Height; y++)
                {
                    for (int x = 0; x < source.Width; x++)
                    {
                        Color pixel = source.GetPixel(x, y);
                        bool isBackground = pixel.A > 0
                            && pixel.R >= WhiteThreshold
                            && pixel.G >= WhiteThreshold
                            && pixel.B >= WhiteThreshold;

                        result.SetPixel(
                            x,
                            y,
                            isBackground ? Color.Transparent : Color.FromArgb(pixel.A, pixel.R, pixel.G, pixel.B));
                    }
                }

                return result;
            }
        }

        #endregion

        #region Отображение

        /// <summary>
        /// Преобразование процента заряда в индекс иконки (0–4)
        /// </summary>
        /// <param name="soc"> процент заряда </param>
        /// <returns> индекс икноки </returns>
        public static int SocToIconIndex(float soc)
        {
            for (int i = SocIconThresholds.Length - 1; i >= 0; i--)
            {
                if (soc >= SocIconThresholds[i])
                    return i + 1;
            }

            return 0;
        }

        /// <summary>
        /// Обновление PictureBox соответствующей иконкой заряда без лишних перерисовок        
        /// </summary>
        /// <param name="pictureBox"> элемент формы для отображения иконки </param>
        /// <param name="soc"> процент заряда </param>
        public void UpdatePictureBox(PictureBox pictureBox, float soc)
        {
            if (pictureBox == null || !IsLoaded)
                return;

            int index = SocToIconIndex(soc);
            if (index == lastIndex)
                return;

            Image icon = icons[index];
            if (icon == null)
                return;

            pictureBox.Image = icon;
            lastIndex = index;
        }

        #endregion

        #region Освобождение ресурсов

        public void Dispose()
        {
            DisposeImages();
        }

        private void DisposeImages()
        {
            for (int i = 0; i < icons.Length; i++)
            {
                if (icons[i] != null)
                {
                    icons[i].Dispose();
                    icons[i] = null;
                }
            }
        }

        #endregion
    }
}
