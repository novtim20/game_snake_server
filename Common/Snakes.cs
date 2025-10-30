using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public class Snakes
    {
        public class Point
        {
            public int X { get; set; }
            public int Y { get; set; }
            public Point(int X, int Y)
            {
                this.X = X;
                this.X = X;
            }
            public Point() { }
        }
        public enum Direction
        {
            Left,
            Right,
            Up,
            Down,
            Start
        }
        public List<Point> Points = new List<Point>();
        public Direction direction = Direction.Start;
        public bool GameOver = false;
    }
    public class Leaders
    {
        public string Name { get; set; }
        public int Points { get; set; }
    }
    public class ViewModelGames
    {
        public Snakes SnakesPlayers = new Snakes();
        public Snakes.Point Points = new Snakes.Point();
        public int Top = 0;
        public int IdSnake { get; set; }
    }
    public class ViewModelUserSetting
    {
        public string IPAddress { get; set; }
        public string Port { get; set; }
        public string Name { get; set; }
        public int IdSnake = -1;
    }
}