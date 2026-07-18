using System;
using Tanks.Entities;

namespace Tanks.AI
{
    public class EnemyAI
    {
        private Random random = new Random();
        private Tank enemy;
        private Tank player;
        private float thinkTimer = 0f;
        private float thinkInterval = 0.4f;
        private Tank.Direction currentMoveDirection;
        private float directionChangeTimer = 0f;

        public EnemyAI(Tank enemy, Tank player)
        {
            this.enemy = enemy;
            this.player = player;
            currentMoveDirection = (Tank.Direction)random.Next(0, 4);
        }

        public void Update(float deltaTime)
        {
            if (!enemy.IsAlive || !player.IsAlive) return;

            thinkTimer += deltaTime;
            directionChangeTimer += deltaTime;

            if (thinkTimer < thinkInterval) return;
            thinkTimer = 0;

            if (CanSeePlayer())
            {
                enemy.Shoot();
                TurnTowardsPlayer();
                return;
            }

            if (directionChangeTimer > 2f)
            {
                directionChangeTimer = 0;
                if (random.NextDouble() < 0.6f)
                {
                    MoveTowardsPlayer();
                }
                else
                {
                    currentMoveDirection = (Tank.Direction)random.Next(0, 4);
                }
            }

            enemy.TryMove(currentMoveDirection);
        }

        private bool CanSeePlayer()
        {
            if (enemy.X == player.X)
            {
                int minY = Math.Min(enemy.Y, player.Y);
                int maxY = Math.Max(enemy.Y, player.Y);
                for (int y = minY + 1; y < maxY; y++)
                {
                    if (enemy.map.IsSolidWall(enemy.X, y) || enemy.map.IsDamagedWall(enemy.X, y))
                        return false;
                }
                return true;
            }
            else if (enemy.Y == player.Y)
            {
                int minX = Math.Min(enemy.X, player.X);
                int maxX = Math.Max(enemy.X, player.X);
                for (int x = minX + 1; x < maxX; x++)
                {
                    if (enemy.map.IsSolidWall(x, enemy.Y) || enemy.map.IsDamagedWall(x, enemy.Y))
                        return false;
                }
                return true;
            }
            return false;
        }

        private void TurnTowardsPlayer()
        {
            if (enemy.X < player.X)
                enemy.SetDirection(Tank.Direction.Right);
            else if (enemy.X > player.X)
                enemy.SetDirection(Tank.Direction.Left);
            else if (enemy.Y < player.Y)
                enemy.SetDirection(Tank.Direction.Down);
            else if (enemy.Y > player.Y)
                enemy.SetDirection(Tank.Direction.Up);
        }

        private void MoveTowardsPlayer()
        {
            int dx = player.X - enemy.X;
            int dy = player.Y - enemy.Y;

            if (Math.Abs(dx) > Math.Abs(dy))
            {
                currentMoveDirection = dx > 0 ? Tank.Direction.Right : Tank.Direction.Left;
            }
            else
            {
                currentMoveDirection = dy > 0 ? Tank.Direction.Down : Tank.Direction.Up;
            }

            if (random.NextDouble() < 0.2f)
            {
                currentMoveDirection = (Tank.Direction)random.Next(0, 4);
            }
        }
    }
}