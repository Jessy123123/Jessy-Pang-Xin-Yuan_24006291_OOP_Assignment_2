using System;
using System.Collections.Generic;
namespace OOP_Assignment_2
{
    public class Quiz
    {
        private string question;
        private string correctAnswer;
        private List<string> choices;
        private bool answered;
        private bool answeredCorrectly;

        // Public Properties (Encapsulation)
        public string Question
        {
            get { return question; }
            private set { question = value; }
        }
        public string CorrectAnswer
        {
            get { return correctAnswer; }
            private set { correctAnswer = value; }
        }
        public List<string> Choices
        {
            get { return choices; }
            private set { choices = value; }
        }
        public bool IsAnswered
        {
            get { return answered; }
        }

        private string hint;

        public string Hint
        {
            get { return hint; }
            private set { hint = value; }
        }

        // Constructor — one question per Quiz object
        public Quiz(string question, string correctAnswer, List<string> choices, string hint)
        {
            this.question = question;
            this.correctAnswer = correctAnswer;
            this.choices = choices;
            this.hint = hint;
            this.answered = false;
            this.answeredCorrectly = false;
        }

        // Display the question with A/B/C/D choices
        public void DisplayQuestion()
        {
            Console.WriteLine("\n" + question);
            string[] labels = { "A", "B", "C", "D" };
            for (int i = 0; i < choices.Count; i++)
            {
                Console.WriteLine(labels[i] + ". " + choices[i]);
            }
        }

        // Check the player's answer and record result
        public void CheckAnswer(string playerAnswer)
        {
            if (playerAnswer.Trim().Equals(correctAnswer, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Correct! You earned a key!");
                answeredCorrectly = true;
            }
            else
            {
                Console.WriteLine("Incorrect! The level will restart.");
                answeredCorrectly = false;
            }
            answered = true;
        }

        // Returns true if the player answered this quiz correctly
        public bool IsAnswerCorrect(string playerAnswer)
        {
            return playerAnswer.Trim().Equals(correctAnswer, StringComparison.OrdinalIgnoreCase);
        }

        // Display the question-specific hint
        public void ShowHint()
        {
            Console.WriteLine("Hint: " + hint);
        }
    }
}