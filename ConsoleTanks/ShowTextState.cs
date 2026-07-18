using System;
using System.Collections.Generic;
using System.Text;
using Tanks.Core;

namespace Tanks.States
{
    public class ShowTextState : BaseGameState
    {
        private string title;
        private string subtitle;
        private float duration;
        private float timer;
        private bool isDone;
        private bool isInfinite;

        public ShowTextState(string title, string subtitle = "", float duration = 2f)
        {
            this.title = title;
            this.subtitle = subtitle;
            this.duration = duration;
            timer = 0;
            isDone = false;
            isInfinite = duration >= 999f;
        }

        public override void Update(float deltaTime)
        {
            if (isDone) return;

            timer += deltaTime;

            if (isInfinite)
            {
                return;
            }

            if (timer >= duration)
            {
                isDone = true;
            }
        }

        public override void Draw(ConsoleRenderer renderer)
        {
            renderer.Clear();

            int boxWidth = 40;
            int boxHeight = 10;
            int startX = (renderer.width - boxWidth) / 2;
            int startY = (renderer.height - boxHeight) / 2;

            for (int i = 0; i < boxWidth; i++)
            {
                renderer.SetPixel(startX + i, startY, '=', 2);
                renderer.SetPixel(startX + i, startY + boxHeight - 1, '=', 2);
            }

            for (int i = 0; i < boxHeight; i++)
            {
                renderer.SetPixel(startX, startY + i, '|', 2);
                renderer.SetPixel(startX + boxWidth - 1, startY + i, '|', 2);
            }

            renderer.SetPixel(startX, startY, '+', 2);
            renderer.SetPixel(startX + boxWidth - 1, startY, '+', 2);
            renderer.SetPixel(startX, startY + boxHeight - 1, '+', 2);
            renderer.SetPixel(startX + boxWidth - 1, startY + boxHeight - 1, '+', 2);

            int titleX = (renderer.width - title.Length) / 2;
            int titleY = startY + 3;
            renderer.DrawString(title, titleX, titleY, ConsoleColor.Yellow);

            if (!string.IsNullOrEmpty(subtitle))
            {
                int subX = (renderer.width - subtitle.Length) / 2;
                int subY = startY + 5;
                renderer.DrawString(subtitle, subX, subY, ConsoleColor.White);
            }

            if (isInfinite)
            {
                string hint = "Press SPACE to continue...";
                int hintX = (renderer.width - hint.Length) / 2;
                int hintY = startY + 8;
                renderer.DrawString(hint, hintX, hintY, ConsoleColor.Gray);
            }
        }

        public override void Reset()
        {
            timer = 0;
            isDone = false;
        }

        public override bool IsDone()
        {
            return isDone;
        }
    }
}
