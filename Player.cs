using System;
namespace OOP_Assignment_2
{
    public class Player
    {
        private string playerName;
        private int currentPosition;
        private int collectedKeys;
        private int currentLevel;

        public Player(string name) // Constructor
        {
            playerName = name;
            currentPosition = 0;
            collectedKeys = 0;
            currentLevel = 1;
        }

        // Public Properties (Encapsulation)
        public string PlayerName
        {
            get { return playerName; }
            set { playerName = value; }
        }
        public int CurrentPosition
        {
            get { return currentPosition; }
            set { currentPosition = value; }
        }

        // CollectedKeys is readable and writable by GameManager
        public int CollectedKeys
        {
            get { return collectedKeys; }
            set { collectedKeys = value; }
        }

        // Methods
        public void MoveRight()
        {
            currentPosition++;
            Console.WriteLine(playerName + " moved right. Position: " + currentPosition);
        }
        public void MoveLeft()
        {
            if (currentPosition > 0)
            {
                currentPosition--;
                Console.WriteLine(playerName + " moved left. Position: " + currentPosition);
            }
            else
            {
                Console.WriteLine(playerName + " cannot move further left.");
            }
        }
        public void Jump()
        {
            Console.WriteLine(playerName + " jumped!");
        }
        public void ResetPosition()
        {
            currentPosition = 0;
            Console.WriteLine(playerName + "'s position has been reset.");
        }

        // Returns the current level the player is on
        public int CurrentLevel()
        {
            return currentLevel;
        }

        // Called by GameManager when advancing to next level
        public void AdvanceLevel()
        {
            currentLevel++;
            Console.WriteLine(playerName + " advanced to Level " + currentLevel + "!");
        }
    }
}