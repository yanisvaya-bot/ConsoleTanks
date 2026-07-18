using System;

namespace Tanks.Core
{
    public class ConsoleRenderer
    {
        public int width { get; private set; }
        public int height { get; private set; }

        private readonly ConsoleColor[] _colors;
        private readonly char[,] _pixels;
        private readonly byte[,] _pixelColors;
        private readonly char[,] _previousPixels;
        private readonly byte[,] _previousColors;

        public ConsoleColor bgColor { get; set; }

        public ConsoleRenderer(ConsoleColor[] colors)
        {
            _colors = colors;

            width = Console.WindowWidth;
            height = Console.WindowHeight;

            _pixels = new char[width, height];
            _pixelColors = new byte[width, height];
            _previousPixels = new char[width, height];
            _previousColors = new byte[width, height];
        }

        public void SetPixel(int x, int y, char value, byte color)
        {
            if (x < 0 || y < 0 || x >= width || y >= height)
                return;

            _pixels[x, y] = value;
            _pixelColors[x, y] = color;
        }

        public void Clear()
        {
            for (int x = 0; x < width; x++)
                for (int y = 0; y < height; y++)
                {
                    _pixels[x, y] = '\0';
                    _pixelColors[x, y] = 0;
                }
        }

        public void Render()
        {
            Console.CursorVisible = false;

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    char currentPixel = _pixels[x, y];
                    byte currentColor = _pixelColors[x, y];
                    char previousPixel = _previousPixels[x, y];
                    byte previousColor = _previousColors[x, y];

                    if (currentPixel != previousPixel || currentColor != previousColor)
                    {
                        Console.SetCursorPosition(x, y);

                        if (currentPixel == '\0')
                        {
                            Console.Write(' ');
                        }
                        else
                        {
                            Console.ForegroundColor = _colors[currentColor];
                            Console.Write(currentPixel);
                        }

                        _previousPixels[x, y] = currentPixel;
                        _previousColors[x, y] = currentColor;
                    }
                }
            }

            Console.ResetColor();
        }

        public void DrawString(string text, int x, int y, ConsoleColor color)
        {
            int idx = Array.IndexOf(_colors, color);
            if (idx < 0) return;

            for (int i = 0; i < text.Length; i++)
            {
                SetPixel(x + i, y, text[i], (byte)idx);
            }
        }
    }
}