using System;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace NativeScreensaver
{
    static class Program
    {
        [DllImport("user32.dll")]
        private static extern IntPtr SetParent(IntPtr hWndChild, IntPtr hWndNewParent);

        static void Main(string[] args)
        {
            Application.EnableVisualStyles();

            // Обработка параметров
            if (args.Length > 0)
            {
                string arg = args[0].ToLower().Trim().Substring(0, 2);
                switch (arg)
                {
                    case "/s": // Запуск заставки
                        RunScreensaver();
                        break;
                    case "/c": // Настройки
                        ShowSettings();
                        break;
                    case "/p": // Превью
                        ShowPreview(args[1]);
                        break;
                    default:
                        MessageBox.Show("Неизвестный параметр");
                        break;
                }
            }
            else
            {
                // Режим по умолчанию
                RunScreensaver();
            }
        }

        static void RunScreensaver()
        {
            Form screensaverForm = new Form
            {
                FormBorderStyle = FormBorderStyle.None,
                WindowState = FormWindowState.Maximized,
                TopMost = true
            };

            // Добавьте анимацию (например, мигающий курсор)
            screensaverForm.Paint += (sender, e) =>
            {
                e.Graphics.DrawString("C:\\> _", new Font("Consolas", 24), Brushes.White, 50, 50);
            };

            // Закрытие при движении мыши/нажатии клавиш
            screensaverForm.KeyPress += (sender, e) => Application.Exit();
            screensaverForm.MouseMove += (sender, e) => Application.Exit();

            Application.Run(screensaverForm);
        }

        static void ShowPreview(string hwnd)
        {
            IntPtr previewWnd = new IntPtr(long.Parse(hwnd));
            Form previewForm = new Form
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None
            };
            SetParent(previewForm.Handle, previewWnd);
            previewForm.Show();
        }

        static void ShowSettings()
        {
            MessageBox.Show("Настройки скринсейвера (пример)");
        }
    }
}
