using System;
using System.Collections.Generic;
using System.Threading;

namespace SnakeGame
{
    class Program
    {
        static int width = 40;
        static int height = 20;
        static List<(int x, int y)> snake = new List<(int, int)>();
        static (int x, int y) food;
        static ConsoleKey direction = ConsoleKey.Right;
        static bool gameOver = false;
        static int score = 0;
        static Random random = new Random();

        static void Main(string[] args)
        {
            Console.CursorVisible = false;
            InitGame();
            
            while (!gameOver)
            {
                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true).Key;
                    ChangeDirection(key);
                }
                
                Move();
                CheckCollision();
                Draw();
                Thread.Sleep(150);
            }
            
            Console.Clear();
            Console.SetCursorPosition(width / 2 - 5, height / 2);
            Console.WriteLine("GAME OVER!");
            Console.SetCursorPosition(width / 2 - 7, height / 2 + 1);
            Console.WriteLine($"Score: {score}");
            Console.SetCursorPosition(width / 2 - 10, height / 2 + 3);
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        static void InitGame()
        {
            snake.Clear();
            snake.Add((10, 10));
            snake.Add((9, 10));
            snake.Add((8, 10));
            score = 0;
            gameOver = false;
            direction = ConsoleKey.Right;
            SpawnFood();
        }

        static void SpawnFood()
        {
            bool validPosition;
            do
            {
                validPosition = true;
                food = (random.Next(1, width - 1), random.Next(1, height - 1));
                
                foreach (var segment in snake)
                {
                    if (segment.x == food.x && segment.y == food.y)
                    {
                        validPosition = false;
                        break;
                    }
                }
            } while (!validPosition);
        }

        static void ChangeDirection(ConsoleKey key)
        {
            if (key == ConsoleKey.UpArrow && direction != ConsoleKey.DownArrow)
                direction = ConsoleKey.UpArrow;
            else if (key == ConsoleKey.DownArrow && direction != ConsoleKey.UpArrow)
                direction = ConsoleKey.DownArrow;
            else if (key == ConsoleKey.LeftArrow && direction != ConsoleKey.RightArrow)
                direction = ConsoleKey.LeftArrow;
            else if (key == ConsoleKey.RightArrow && direction != ConsoleKey.LeftArrow)
                direction = ConsoleKey.RightArrow;
            else if (key == ConsoleKey.Q || key == ConsoleKey.Escape)
                gameOver = true;
        }

        static void Move()
        {
            var head = snake[0];
            (int x, int y) newHead;

            switch (direction)
            {
                case ConsoleKey.UpArrow:
                    newHead = (head.x, head.y - 1);
                    break;
                case ConsoleKey.DownArrow:
                    newHead = (head.x, head.y + 1);
                    break;
                case ConsoleKey.LeftArrow:
                    newHead = (head.x - 1, head.y);
                    break;
                case ConsoleKey.RightArrow:
                    newHead = (head.x + 1, head.y);
                    break;
                default:
                    newHead = head;
                    break;
            }

            snake.Insert(0, newHead);

            if (newHead.x == food.x && newHead.y == food.y)
            {
                score += 10;
                SpawnFood();
            }
            else
            {
                snake.RemoveAt(snake.Count - 1);
            }
        }

        static void CheckCollision()
        {
            var head = snake[0];

            if (head.x <= 0 || head.x >= width - 1 || 
                head.y <= 0 || head.y >= height - 1)
            {
                gameOver = true;
                return;
            }

            for (int i = 1; i < snake.Count; i++)
            {
                if (snake[i].x == head.x && snake[i].y == head.y)
                {
                    gameOver = true;
                    break;
                }
            }
        }

        static void Draw()
        {
            Console.Clear();
            
            // Draw border
            for (int i = 0; i < width; i++)
            {
                Console.SetCursorPosition(i, 0);
                Console.Write("#");
                Console.SetCursorPosition(i, height - 1);
                Console.Write("#");
            }
            for (int i = 0; i < height; i++)
            {
                Console.SetCursorPosition(0, i);
                Console.Write("#");
                Console.SetCursorPosition(width - 1, i);
                Console.Write("#");
            }

            // Draw food
            Console.SetCursorPosition(food.x, food.y);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("●");

            // Draw snake
            Console.ForegroundColor = ConsoleColor.Green;
            for (int i = 0; i < snake.Count; i++)
            {
                Console.SetCursorPosition(snake[i].x, snake[i].y);
                if (i == 0)
                    Console.Write("█");
                else
                    Console.Write("▓");
            }

            // Draw score
            Console.ForegroundColor = ConsoleColor.White;
            Console.SetCursorPosition(2, height);
            Console.Write($"Score: {score} | Press Q to quit");

            Console.ResetColor();
        }
    }
}
