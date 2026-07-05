using Serilog;
using System;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

namespace MONITOR
{
    static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                Application.Run(new Form1());
            }
            catch (Exception ex)
            {
                var details = BuildExceptionDetails(ex);
                Log.Error(ex, "Критическая ошибка запуска приложения");
                MessageBox.Show(details, "Ошибка запуска", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        /// <summary>
        /// Формирование развёрнутого текстового описания исключения для диалога ошибки
        /// </summary>
        private static string BuildExceptionDetails(Exception ex)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Произошла ошибка при запуске приложения.");
            sb.AppendLine();

            int depth = 0;
            Exception current = ex;
            while (current != null)
            {
                sb.AppendLine($"[{depth}] {current.GetType().FullName}");
                sb.AppendLine(current.Message);
                if (!string.IsNullOrWhiteSpace(current.StackTrace))
                {
                    sb.AppendLine(current.StackTrace);
                }
                sb.AppendLine();
                current = current.InnerException;
                depth++;
            }

            if (ex is TargetInvocationException tie && tie.InnerException != null)
            {
                sb.AppendLine("Внутреннее исключение TargetInvocationException указано выше.");
            }

            return sb.ToString();
        }
    }
}
