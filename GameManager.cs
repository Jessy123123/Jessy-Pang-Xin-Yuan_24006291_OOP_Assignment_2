using System;
namespace OOP_Assignment_2
{
    public class GameManager
    {
        private Player player;
        private GameLevel currentLevel;
        private Timer timer;
        private const int KeysRequiredToAdvance = 3;

        // Constructor
        public GameManager(Player player, GameLevel currentLevel, Timer timer)
        {
            this.player = player;
            this.currentLevel = currentLevel;
            this.timer = timer;
        }

        // Start the game
        public void StartGame()
        {
            Console.WriteLine("\nGame Started!");
            currentLevel.StartLevel();
            timer.Start();
        }

        // Restart the current level and reset keys collected in this level
        public void RestartLevel()
        {
            Console.WriteLine("\nRestarting Level...");
            player.ResetPosition();
            timer.Reset();
            currentLevel.StartLevel();
        }

        // Unlock Advanced Level after collecting 3 keys in Beginner Level
        public void UnlockNextLevel()
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("  Beginner Level Complete!");
            Console.WriteLine("  You collected 3 keys — Advanced Level is now UNLOCKED!");
            Console.WriteLine("========================================");
            player.CollectedKeys = 0; // reset keys for Advanced Level
            currentLevel = new AdvancedLevel();
            currentLevel.StartLevel();
            timer.Reset();
            timer.Start();
        }

        // Handle lose condition when timer runs out
        public void HandleLose()
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("  YOU LOSE! Time is up. Try again.");
            Console.WriteLine("========================================");
            Console.ReadKey();
            RestartLevel();
        }

        // Handle the full quiz flow for the current level
        // Each correct answer = 1 key; 3 keys needed to advance
        public void HandleQuiz()
        {
            if (timer.IsTimeUp())
            {
                HandleLose();
                return;
            }

            Console.WriteLine("\n--- Quiz Time! Answer correctly to collect keys ---");
            Console.WriteLine("Keys collected so far: " + player.CollectedKeys + " / " + KeysRequiredToAdvance);

            for (int i = 0; i < currentLevel.QuizList.Count; i++)
            {
                if (timer.IsTimeUp())
                {
                    HandleLose();
                    return;
                }

                Quiz quiz = currentLevel.QuizList[i];

                Console.WriteLine("\n[Key " + (i + 1) + " of " + KeysRequiredToAdvance + "]");
                quiz.DisplayQuestion();
                quiz.ShowHint();

                Console.Write("Your answer (A/B/C/D): ");
                string playerAnswer = Console.ReadLine() ?? "";

                quiz.CheckAnswer(playerAnswer);

                if (quiz.IsAnswerCorrect(playerAnswer))
                {
                    player.CollectedKeys++;
                    Console.WriteLine("Keys collected: " + player.CollectedKeys + " / " + KeysRequiredToAdvance);
                }
                else
                {
                    // Wrong answer — restart level and reset quiz progress
                    Console.WriteLine("Restarting level. Keys collected this level have been reset.");
                    player.CollectedKeys = 0;
                    RestartLevel();
                    return; // exit so caller can re-invoke HandleQuiz if needed
                }
            }

            // All 3 quizzes answered correctly in this level
            currentLevel.CompleteLevel();
            TimeSpan elapsed = timer.ElapsedSinceStart;
            Console.WriteLine("Time used: " + (int)elapsed.TotalMinutes + " min " + elapsed.Seconds + " sec");

            if (currentLevel is BeginnerLevel)
            {
                UnlockNextLevel();
                // Now run quiz for Advanced Level
                HandleQuiz();
            }
            else if (currentLevel is AdvancedLevel)
            {
                player.AdvanceLevel();
                Console.WriteLine("\n========================================");
                Console.WriteLine("  Congratulations, " + player.PlayerName + "!");
                Console.WriteLine("  You collected all 6 keys across both levels!");
                Console.WriteLine("  You have earned a badge and completed the game!");
                Console.WriteLine("========================================");
            }
        }
    }
}