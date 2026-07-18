using Tanks.Core;

namespace Tanks.Entities
{
    public interface IEntity
    {
        int X { get; set; }
        int Y { get; set; }
        bool IsAlive { get; set; }
        void Update(float deltaTime);
        void Draw(ConsoleRenderer renderer);
        void TakeDamage(int damage);
    }
}