using System;
using System.Collections.Generic;
using System.Security.Principal;
using Tanks.Core;
using Tanks;

namespace Tanks.Entities
{
    public class Tank : IEntity
    {
        public int X { get; set; }
        public int Y { get; set; }
        public bool IsAlive { get; set; } = true;
        public int Health { get; private set; }
        public Direction CurrentDirection { get; private set; }
        public bool IsPlayer { get; private set; }

        private float moveCooldown = 0f;
        private float shootCooldown = 0f;
        public float MoveDelay { get; private set; }
        public float ShootDelay { get; private set; }
        public int Damage { get; private set; }
        public int BulletSpeed { get; private set; }

        public GameMap map;
        private List<IEntity> entities;
        private List<Bullet> bullets;

        public enum Direction
        {
            Up, Down, Left, Right
        }

        public Tank(int x, int y, bool isPlayer, float moveDelay, float shootDelay,
                   int damage, int bulletSpeed, GameMap map, List<IEntity> entities, List<Bullet> bullets,
                   int health = 5)
        {
            X = x;
            Y = y;
            IsPlayer = isPlayer;
            MoveDelay = moveDelay;
            ShootDelay = shootDelay;
            Damage = damage;
            BulletSpeed = bulletSpeed;
            this.map = map;
            this.entities = entities;
            this.bullets = bullets;
            CurrentDirection = Direction.Up;
            Health = health;
        }

        public void SetDirection(Direction direction)
        {
            CurrentDirection = direction;
        }

        public bool TryMove(Direction direction)
        {
            if (moveCooldown > 0 || !IsAlive) return false;

            int newX = X, newY = Y;

            switch (direction)
            {
                case Direction.Up: newY--; break;
                case Direction.Down: newY++; break;
                case Direction.Left: newX--; break;
                case Direction.Right: newX++; break;
            }

            if (!map.IsWalkable(newX, newY))
                return false;

            foreach (var entity in entities)
            {
                if (entity == this || !entity.IsAlive) continue;
                if (entity.X == newX && entity.Y == newY)
                    return false;
            }

            X = newX;
            Y = newY;
            CurrentDirection = direction;
            moveCooldown = MoveDelay;
            return true;
        }

        public void Shoot()
        {
            if (shootCooldown > 0 || !IsAlive) return;

            int bulletX = X, bulletY = Y;
            int wallX = X, wallY = Y;

            switch (CurrentDirection)
            {
                case Direction.Up:
                    bulletY--;
                    wallX = X;
                    wallY = Y - 1;
                    break;
                case Direction.Down:
                    bulletY++;
                    wallX = X;
                    wallY = Y + 1;
                    break;
                case Direction.Left:
                    bulletX--;
                    wallX = X - 1;
                    wallY = Y;
                    break;
                case Direction.Right:
                    bulletX++;
                    wallX = X + 1;
                    wallY = Y;
                    break;
            }

            // Если стена прямо перед танком — разрушаем её сразу
            if (map.IsSolidWall(wallX, wallY) || map.IsDamagedWall(wallX, wallY))
            {
                map.HitWall(wallX, wallY);
                shootCooldown = ShootDelay;
                return;
            }

            // Если стены нет — создаём пулю
            var bullet = new Bullet(bulletX, bulletY, CurrentDirection, Damage, BulletSpeed, map, entities, this);
            bullets.Add(bullet);
            shootCooldown = ShootDelay;
        }

        public void Update(float deltaTime)
        {
            if (!IsAlive) return;

            if (moveCooldown > 0)
                moveCooldown -= deltaTime;
            if (shootCooldown > 0)
                shootCooldown -= deltaTime;
        }

        public void Draw(ConsoleRenderer renderer)
        {
            if (!IsAlive) return;

            char symbol;
            byte color;

            if (IsPlayer)
            {
                symbol = CurrentDirection switch
                {
                    Direction.Up => '▲',
                    Direction.Down => '▼',
                    Direction.Left => '◄',
                    Direction.Right => '►',
                    _ => '▲'
                };
                color = 1;
            }
            else
            {
                symbol = CurrentDirection switch
                {
                    Direction.Up => '▲',
                    Direction.Down => '▼',
                    Direction.Left => '◄',
                    Direction.Right => '►',
                    _ => '▲'
                };
                color = 4;
            }

            renderer.SetPixel(X, Y, symbol, color);
        }

        public void TakeDamage(int damage)
        {
            Health -= damage;
            if (Health <= 0)
            {
                IsAlive = false;
            }
        }
    }
}


    
