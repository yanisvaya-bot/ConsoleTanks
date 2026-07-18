using System.Collections.Generic;
using Tanks.Core;
using Tanks.Entities;
using Tanks;

namespace Tanks.Entities
{
    public class Bullet : IEntity
    {
        public int X { get; set; }
        public int Y { get; set; }
        public bool IsAlive { get; set; } = true;
        public int Damage { get; private set; }
        public Tank.Direction Direction { get; private set; }
        public Tank Owner { get; private set; }

        private float speed;
        private GameMap map;
        private List<IEntity> entities;

        public Bullet(int x, int y, Tank.Direction direction, int damage, float speed,
                     GameMap map, List<IEntity> entities, Tank owner)
        {
            X = x;
            Y = y;
            Direction = direction;
            Damage = damage;
            this.speed = speed;
            this.map = map;
            this.entities = entities;
            Owner = owner;
        }

        public void Update(float deltaTime)
        {
            if (!IsAlive) return;

            // Проверка: враг на текущей позиции пули (в упор)
            foreach (var entity in entities)
            {
                if (entity == Owner || !entity.IsAlive) continue;
                if (entity.X == X && entity.Y == Y)
                {
                    entity.TakeDamage(Damage);
                    IsAlive = false;
                    return;
                }
            }

            // Движение пули
            switch (Direction)
            {
                case Tank.Direction.Up: Y--; break;
                case Tank.Direction.Down: Y++; break;
                case Tank.Direction.Left: X--; break;
                case Tank.Direction.Right: X++; break;
            }

            if (X < 0 || Y < 0 || X >= map.Width || Y >= map.Height)
            {
                IsAlive = false;
                return;
            }

            if (map.IsSolidWall(X, Y) || map.IsDamagedWall(X, Y))
            {
                map.HitWall(X, Y);
                IsAlive = false;
                return;
            }

            foreach (var entity in entities)
            {
                if (entity == Owner || !entity.IsAlive) continue;
                if (entity.X == X && entity.Y == Y)
                {
                    entity.TakeDamage(Damage);
                    IsAlive = false;
                    return;
                }
            }
        }

        public void Draw(ConsoleRenderer renderer)
        {
            if (!IsAlive) return;
            renderer.SetPixel(X, Y, '*', 5);
        }

        public void TakeDamage(int damage)
        {
            // Пули не получают урон
        }
    }
}