using Tanks.Core;

namespace Tanks
{
    public class GameMap
    {
        public int Width { get; private set; }
        public int Height { get; private set; }
        public char[,] MapData { get; private set; }

        public const char WALL_SOLID = '▓';
        public const char WALL_DAMAGED = '/';
        public const char WALL_WATER = '~';
        public const char WALL_DESTROYED = ' ';
        public const char EMPTY = ' ';

        public GameMap(char[,] mapData)
        {
            MapData = mapData;
            Width = mapData.GetLength(0);
            Height = mapData.GetLength(1);
        }

        public bool IsWalkable(int x, int y)
        {
            if (x < 0 || y < 0 || x >= Width || y >= Height)
                return false;

            char cell = MapData[x, y];
            return cell != WALL_SOLID && cell != WALL_DAMAGED && cell != WALL_WATER;
        }

        public bool IsWater(int x, int y)
        {
            if (x < 0 || y < 0 || x >= Width || y >= Height)
                return false;
            return MapData[x, y] == WALL_WATER;
        }

        public bool IsSolidWall(int x, int y)
        {
            if (x < 0 || y < 0 || x >= Width || y >= Height)
                return false;
            return MapData[x, y] == WALL_SOLID;
        }

        public bool IsDamagedWall(int x, int y)
        {
            if (x < 0 || y < 0 || x >= Width || y >= Height)
                return false;
            return MapData[x, y] == WALL_DAMAGED;
        }

        public void HitWall(int x, int y)
        {
            if (IsSolidWall(x, y))
            {
                MapData[x, y] = WALL_DAMAGED;
            }
            else if (IsDamagedWall(x, y))
            {
                MapData[x, y] = WALL_DESTROYED;
            }
        }

        public void Draw(ConsoleRenderer renderer)
        {
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    char cell = MapData[x, y];
                    byte color = 0;

                    if (cell == WALL_SOLID)
                        color = 2;
                    else if (cell == WALL_DAMAGED)
                        color = 3;
                    else if (cell == WALL_WATER)
                        color = 3;
                    else
                        continue;

                    renderer.SetPixel(x, y, cell, color);
                }
            }
        }
    }
}