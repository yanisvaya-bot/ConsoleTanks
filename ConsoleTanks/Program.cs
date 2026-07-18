using System;
using System.Threading;
using Tanks.Core;
using Tanks.States;

namespace Tanks
{
    public class Program
    {
        public static void Main()
        {
            try
            {
                Console.Title = "Tanks Game";
            }
            catch { }

            Console.OutputEncoding = System.Text.Encoding.UTF8;

            var renderer = new ConsoleRenderer(
                new ConsoleColor[]
                {
                    ConsoleColor.Black,
                    ConsoleColor.Green,
                    ConsoleColor.Gray,
                    ConsoleColor.Blue,
                    ConsoleColor.Red,
                    ConsoleColor.Yellow
                });

            renderer.bgColor = ConsoleColor.Black;

            var gameLogic = new TanksGameLogic(renderer);

            var input = new ConsoleInput();
            gameLogic.InitializeInput(input);

            DateTime lastFrameTime = DateTime.Now;

            while (true)
            {
                input.Update();

                DateTime now = DateTime.Now;
                float deltaTime = (float)(now - lastFrameTime).TotalSeconds;
                lastFrameTime = now;

                gameLogic.Update(deltaTime);

                renderer.Clear();
                gameLogic.Draw(renderer);
                renderer.Render();

                Thread.Sleep(16);
            }
        }
    }
}