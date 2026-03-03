using System;

namespace OOP_Assignment_2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("  Welcome to C# Deep Sea Learning Game  ");
            Console.WriteLine("========================================");

            // Object Creation
            Console.Write("\nPlease enter your name: ");
            string playerName = Console.ReadLine() ?? "Guest"; // if input is null, use "Guest"
            Console.WriteLine();

            Player player = new Player(playerName);
            GameLevel currentLevel = new BeginnerLevel();
            Timer timer = new Timer(300);
            GameManager manager = new GameManager(player, currentLevel, timer);

            Console.WriteLine("Player Name   : " + player.PlayerName);
            Console.WriteLine("Current Level : " + player.CurrentLevel());
            Console.WriteLine("Time Limit    : " + timer.RemainingTime.TotalSeconds + " seconds");

            manager.StartGame();   // starts level + timer
            manager.HandleQuiz();  // handles full quiz flow

            Console.WriteLine("\n========================================");
            Console.WriteLine("         Thank you for playing!         ");
            Console.WriteLine("========================================");
        }
    }
}