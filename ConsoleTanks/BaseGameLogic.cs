using Tanks.Core;

namespace Tanks.Core
{
    public abstract class BaseGameLogic : IInputListener
    {
        public abstract void OnArrowDown();
        public abstract void OnArrowLeft();
        public abstract void OnArrowRight();
        public abstract void OnArrowUp();
        public abstract void OnAction();

        public void InitializeInput(ConsoleInput input)
        {
            input.Subscribe(this);
        }

        public abstract void Update(float deltaTime);
        public abstract void Draw(ConsoleRenderer renderer);
    }
}