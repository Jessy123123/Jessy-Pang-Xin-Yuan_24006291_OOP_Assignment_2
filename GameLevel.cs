using System;
using System.Collections.Generic;

namespace OOP_Assignment_2
{
    public abstract class GameLevel
    {
        private int levelNumber;
        private int timeLimit;
        private bool isCompleted;
        private List<Quiz> _quizList; // renamed backing field

        // Public Properties (Encapsulation)
        public int LevelNumber
        {
            get { return levelNumber; }
            protected set { levelNumber = value; }
        }

        public int TimeLimit
        {
            get { return timeLimit; }
            protected set { timeLimit = value; }
        }

        public bool IsCompleted
        {
            get { return isCompleted; }
            protected set { isCompleted = value; }
        }

        public List<Quiz> QuizList // renamed property to follow PascalCase convention
        {
            get { return _quizList; }
            protected set { _quizList = value; }
        }

        public GameLevel(int levelNumber, int timeLimit) // Constructor
        {
            this.levelNumber = levelNumber;
            this.timeLimit = timeLimit;
            this.isCompleted = false;
            this._quizList = new List<Quiz>();
        }

        public virtual void StartLevel() // Start Level
        {
            Console.WriteLine("Level " + levelNumber + " started.");
        }

        public virtual void CompleteLevel() // Mark level as completed
        {
            isCompleted = true;
            Console.WriteLine("Level " + levelNumber + " completed!");
        }
    }
}