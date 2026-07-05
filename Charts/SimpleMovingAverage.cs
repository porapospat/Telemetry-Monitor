using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MONITOR
{
    class SimpleMovingAverage
    {
        private readonly int k;
        private readonly float[] values;

        private int index = 0;
        private float sum = 0;

        /// <summary>
        /// Вычисление скользящего среднего с окном из k последних значений
        /// </summary>
        public SimpleMovingAverage(int k)
        {
            this.k = Math.Max(1, k);
            values = new float[this.k];
        }

        /// <summary>
        /// Добавление нового значения
        /// </summary>
        /// <param name="nextInput"> новое значение </param>
        /// <returns> усреднённый результат </returns>
        public float Update(float nextInput)
        {
            // вычисление новой суммы
            sum = sum - values[index] + nextInput;

            values[index] = nextInput;

            index = (index + 1) % k;

            // вычисление среднего 
            return ((float)sum) / k;
        }
    }
}
