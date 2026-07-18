using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using Tanks.AI;
using Tanks.Core;
using Tanks.Entities;
using Tanks.Levels;

namespace Tanks.States
{
    public class GameplayState : BaseGameState
    {
        public GameMap map;
        private List<IEntity> entities = new List<IEntity>();
        private List<Bullet> bullets = new List<Bullet>();
        public Tank player;
        private List<Tank> enemies = new List<Tank>();
        private List<EnemyAI> enemyAIs = new List<EnemyAI>();
        private int currentLevel = 1;
        private bool levelComplete = false;
        private bool gameOver = false;
        private float gameOverTimer = 0f;
        private bool showGameOverScreen = false;

        public GameplayState(int level = 1)
        {
            currentLevel = level;
            LoadLevel(level);
        }

        private void LoadLevel(int level)
        {
            var mapData = LevelLoader.GetLevel(level);
            map = new GameMap(mapData);

            entities.Clear();
            bullets.Clear();
            enemies.Clear();
            enemyAIs.Clear();
            levelComplete = false;
            gameOver = false;
            showGameOverScreen = false;
            gameOverTimer = 0f;

            // Находим свободное место для игрока
            int playerX = -1, playerY = -1;
            for (int y = 1; y < 5; y++)
            {
                for (int x = 1; x < 5; x++)
                {
                    if (map.IsWalkable(x, y))
                    {
                        playerX = x;
                        playerY = y;
                        break;
                    }
                }
                if (playerX != -1) break;
            }

            if (playerX == -1)
            {
                playerX = 2;
                playerY = 2;
            }

            // Игрок с 5 жизнями
            player = new Tank(playerX, playerY, true, 0.15f, 0.3f, 1, 2, map, entities, bullets, 5);
            entities.Add(player);

            // Количество врагов
            int enemyCount = 2 + level;

            // Спавн врагов по всей карте
            List<(int x, int y)> freePositions = new List<(int, int)>();

            for (int y = 1; y < map.Height - 1; y++)
            {
                for (int x = 1; x < map.Width - 1; x++)
                {
                    if (map.IsWalkable(x, y) && !(x == playerX && y == playerY))
                    {
                        freePositions.Add((x, y));
                    }
                }
            }

            Random rand = new Random();
            for (int i = freePositions.Count - 1; i > 0; i--)
            {
                int j = rand.Next(i + 1);
                var temp = freePositions[i];
                freePositions[i] = freePositions[j];
                freePositions[j] = temp;
            }

            int spawned = 0;
            foreach (var pos in freePositions)
            {
                if (spawned >= enemyCount) break;

                int distX = Math.Abs(pos.x - playerX);
                int distY = Math.Abs(pos.y - playerY);
                if (distX < 3 && distY < 3) continue;

                var enemy = new Tank(pos.x, pos.y, false, 0.2f + level * 0.02f, 0.5f, 1, 2, map, entities, bullets, 2);
                entities.Add(enemy);
                enemies.Add(enemy);
                enemyAIs.Add(new EnemyAI(enemy, player));
                spawned++;
            }

            if (spawned < enemyCount)
            {
                foreach (var pos in freePositions)
                {
                    if (spawned >= enemyCount) break;
                    int distX = Math.Abs(pos.x - playerX);
                    int distY = Math.Abs(pos.y - playerY);
                    if (distX < 2 && distY < 2) continue;

                    var enemy = new Tank(pos.x, pos.y, false, 0.2f + level * 0.02f, 0.5f, 1, 2, map, entities, bullets, 2);
                    entities.Add(enemy);
                    enemies.Add(enemy);
                    enemyAIs.Add(new EnemyAI(enemy, player));
                    spawned++;
                }
            }
        }

        public override void Update(float deltaTime)
        {
            if (gameOver)
            {
                gameOverTimer += deltaTime;
                if (gameOverTimer > 0.3f)
                {
                    showGameOverScreen = true;
                }
                return;
            }

            if (levelComplete) return;

            foreach (var ai in enemyAIs)
                ai.Update(deltaTime);

            foreach (var entity in entities)
                entity.Update(deltaTime);

            for (int i = bullets.Count - 1; i >= 0; i--)
            {
                bullets[i].Update(deltaTime);
                if (!bullets[i].IsAlive)
                    bullets.RemoveAt(i);
            }

            if (!player.IsAlive)
            {
                gameOver = true;
                return;
            }

            if (enemies.All(e => !e.IsAlive) && enemies.Count > 0)
            {
                levelComplete = true;
            }
        }

        public override void Draw(ConsoleRenderer renderer)
        {
            if (showGameOverScreen)
            {
                renderer.Clear();
                DrawGameOver(renderer);
                return;
            }

            renderer.Clear();
            map.Draw(renderer);

            foreach (var entity in entities)
                entity.Draw(renderer);

            foreach (var bullet in bullets)
                bullet.Draw(renderer);

            int infoY = map.Height + 1;
            renderer.DrawString($"Level: {currentLevel}", 1, infoY, ConsoleColor.White);
            renderer.DrawString($"Enemies: {enemies.Count(e => e.IsAlive)}", 1, infoY + 1, ConsoleColor.White);

            string healthText = "Health: ";
            for (int i = 0; i < player.Health; i++)
            {
                healthText += "♥";
            }
            renderer.DrawString(healthText, 1, infoY + 2, ConsoleColor.Green);

            if (levelComplete)
            {
                string msg = "LEVEL COMPLETE!";
                int x = (renderer.width - msg.Length) / 2;
                renderer.DrawString(msg, x, map.Height / 2, ConsoleColor.Yellow);
            }
        }

        private void DrawGameOver(ConsoleRenderer renderer)
        {
            int boxWidth = 40;
            int boxHeight = 12;
            int startX = (renderer.width - boxWidth) / 2;
            int startY = (renderer.height - boxHeight) / 2;

            for (int i = 0; i < boxWidth; i++)
            {
                renderer.SetPixel(startX + i, startY, '═', 2);
                renderer.SetPixel(startX + i, startY + boxHeight - 1, '═', 2);
            }

            for (int i = 0; i < boxHeight; i++)
            {
                renderer.SetPixel(startX, startY + i, '║', 2);
                renderer.SetPixel(startX + boxWidth - 1, startY + i, '║', 2);
            }

            renderer.SetPixel(startX, startY, '╔', 2);
            renderer.SetPixel(startX + boxWidth - 1, startY, '╗', 2);
            renderer.SetPixel(startX, startY + boxHeight - 1, '╚', 2);
            renderer.SetPixel(startX + boxWidth - 1, startY + boxHeight - 1, '╝', 2);

            string title = "GAME OVER!";
            string subtitle = "Press SPACE to restart";
            int titleX = (renderer.width - title.Length) / 2;
            int subX = (renderer.width - subtitle.Length) / 2;

            renderer.DrawString(title, titleX, startY + 4, ConsoleColor.Red);
            renderer.DrawString(subtitle, subX, startY + 7, ConsoleColor.White);
            renderer.DrawString("☠", renderer.width / 2 - 1, startY + 9, ConsoleColor.Red);
        }

        public override void Reset()
        {
            LoadLevel(currentLevel);
        }

        public override bool IsDone()
        {
            return levelComplete || showGameOverScreen;
        }

        public bool IsWin()
        {
            return levelComplete;
        }

        public bool IsGameOver()
        {
            return gameOver;
        }

        public bool ShowGameOverScreen()
        {
            return showGameOverScreen;
        }

        public int GetCurrentLevel()
        {
            return currentLevel;
        }
    }
}
