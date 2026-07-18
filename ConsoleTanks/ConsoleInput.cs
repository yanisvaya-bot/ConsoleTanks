using System;
using System.Collections.Generic;

namespace Tanks.Core
{
    public class ConsoleInput
    {
        public List<IArrowListener> arrowListeners = new List<IArrowListener>();
        public List<IActionListener> actionListeners = new List<IActionListener>();

        public void Subscribe(IArrowListener listener)
        {
            arrowListeners.Add(listener);
        }

        public void Subscribe(IActionListener listener)
        {
            actionListeners.Add(listener);
        }

        public void Subscribe(IInputListener listener)
        {
            arrowListeners.Add(listener);
            actionListeners.Add(listener);
        }

        public void Update()
        {
            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true).Key;

                foreach (var listener in arrowListeners)
                {
                    switch (key)
                    {
                        case ConsoleKey.UpArrow:
                            listener.OnArrowUp();
                            break;
                        case ConsoleKey.DownArrow:
                            listener.OnArrowDown();
                            break;
                        case ConsoleKey.LeftArrow:
                            listener.OnArrowLeft();
                            break;
                        case ConsoleKey.RightArrow:
                            listener.OnArrowRight();
                            break;
                    }
                }

                foreach (var listener in actionListeners)
                {
                    if (key == ConsoleKey.Spacebar || key == ConsoleKey.Enter)
                    {
                        listener.OnAction();
                    }
                }
            }
        }
    }

    public interface IArrowListener
    {
        void OnArrowUp();
        void OnArrowDown();
        void OnArrowLeft();
        void OnArrowRight();
    }

    public interface IActionListener
    {
        void OnAction();
    }

    public interface IInputListener : IArrowListener, IActionListener
    {
    }
}