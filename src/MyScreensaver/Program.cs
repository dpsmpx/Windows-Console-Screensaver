using System;
using System.Windows.Forms;
using System.Drawing;
using System.Runtime.InteropServices;

namespace NativeScreensaver
{
    static class Program
    {
        [DllImport("user32.dll")]
        private static extern IntPtr SetParent(IntPtr hWndChild, IntPtr hWndNewParent);

        // Решение для двойной буферизации через наследование
        class ScreensaverForm : Form
        {
            public ScreensaverForm()
            {
                // Включаем двойную буферизацию
                this.SetStyle(ControlStyles.OptimizedDoubleBuffer |
                            ControlStyles.AllPaintingInWmPaint |
                            ControlStyles.UserPaint, true);
            }
        }

        private static Point? _lastMousePos;
        private static System.Windows.Forms.Timer _animationTimer = new System.Windows.Forms.Timer();
        private static bool _cursorVisible = true;
        private static readonly Font _terminalFont = new Font("Consolas", 14);
        private static readonly string[] _terminalLines = {
            "Microsoft Windows [Version 10.0.22621.3296]",
            "(c) Microsoft Corporation. All rights reserved.",
            "",
            "C:\\Users\\User>"
        };
        private static Bitmap? _backgroundBuffer;
        private static Rectangle _cursorArea;

        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if (args.Length > 0 && args[0].Length >= 2)
            {
                switch (args[0].Substring(0, 2).ToLower())
                {
                    case "/s":
                        RunScreensaver();
                        break;
                    case "/c":
                        ShowSettings();
                        break;
                    case "/p" when args.Length > 1:
                        ShowPreview(args[1]);
                        break;
                }
            }
            else
            {
                RunScreensaver();
            }
        }

        static void RunScreensaver()
        {
            using (ScreensaverForm mainForm = new ScreensaverForm())
            {
                mainForm.FormBorderStyle = FormBorderStyle.None;
                mainForm.WindowState = FormWindowState.Maximized;
                mainForm.TopMost = true;
                mainForm.BackColor = Color.Black;

                mainForm.Load += (s, e) =>
                {
                    _backgroundBuffer = new Bitmap(mainForm.Width, mainForm.Height);
                    using (var g = Graphics.FromImage(_backgroundBuffer))
                    {
                        DrawTerminalText(g);
                        CalculateCursorArea(g);
                    }
                };

                mainForm.Paint += (s, e) =>
                {
                    if (_backgroundBuffer != null)
                    {
                        e.Graphics.DrawImage(_backgroundBuffer, Point.Empty);

                        if (_cursorVisible)
                        {
                            e.Graphics.FillRectangle(Brushes.White, _cursorArea);
                        }
                    }
                };

                _animationTimer.Interval = 500;
                _animationTimer.Tick += (s, e) =>
                {
                    _cursorVisible = !_cursorVisible;
                    mainForm.Invalidate(_cursorArea);
                };
                _animationTimer.Start();

                mainForm.MouseMove += HandleMouseMove;
                mainForm.KeyPress += (s, e) => Application.Exit();
                mainForm.MouseClick += (s, e) => Application.Exit();

                Application.Run(mainForm);
            }
        }

        static void DrawTerminalText(Graphics g)
        {
            const int marginX = 30;
            const int marginY = 30;
            float y = marginY;

            foreach (var line in _terminalLines)
            {
                g.DrawString(line, _terminalFont, Brushes.White, marginX, y);
                y += _terminalFont.Height;
            }
        }

        static void CalculateCursorArea(Graphics g)
        {
            var lastLineSize = g.MeasureString(_terminalLines[^1], _terminalFont);
            float cursorX = 30 + lastLineSize.Width;
            float cursorY = 30 + (_terminalLines.Length - 1) * _terminalFont.Height;

            _cursorArea = new Rectangle(
                (int)cursorX,
                (int)cursorY,
                8,
                _terminalFont.Height
            );
        }

        private static void MainForm_Paint(object sender, PaintEventArgs e)
        {
            const int marginX = 30;
            const int marginY = 30;
            float y = marginY;

            // Рисуем текст терминала
            foreach (var line in _terminalLines)
            {
                e.Graphics.DrawString(line, _terminalFont, Brushes.White, marginX, y);
                y += _terminalFont.Height;
            }

            // Рисуем курсор
            if (_cursorVisible)
            {
                var lastLineSize = e.Graphics.MeasureString(_terminalLines[^1], _terminalFont);
                float cursorX = marginX + lastLineSize.Width;
                float cursorY = marginY + (_terminalLines.Length - 1) * _terminalFont.Height;

                // Прямоугольный курсор как в настоящем терминале
                e.Graphics.FillRectangle(Brushes.White, cursorX, cursorY, 8, _terminalFont.Height);
            }
        }

        private static void HandleMouseMove(object? sender, MouseEventArgs e)
        {
            if (!_lastMousePos.HasValue)
            {
                _lastMousePos = e.Location;
                return;
            }

            if (Math.Abs(e.X - _lastMousePos.Value.X) > 3 ||
                Math.Abs(e.Y - _lastMousePos.Value.Y) > 3)
            {
                Application.Exit();
            }
        }

        static void ShowPreview(string hwnd)
        {
            IntPtr previewHandle = new IntPtr(long.Parse(hwnd));
            Form previewForm = new Form
            {
                Size = new Size(300, 200),
                FormBorderStyle = FormBorderStyle.None
            };
            SetParent(previewForm.Handle, previewHandle);
            previewForm.Show();
        }

        static void ShowSettings()
        {
            MessageBox.Show("Настройки скринсейвера",
                          "Терминальная заставка",
                          MessageBoxButtons.OK,
                          MessageBoxIcon.Information);
        }
    }
}
