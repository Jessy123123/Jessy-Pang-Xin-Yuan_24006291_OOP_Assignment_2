using System.Collections.Generic;
using OOP_Assignment_2;

public class AdvancedLevel : GameLevel
{
    public AdvancedLevel() : base(2, 420) // Level 2, 7 minutes
    {
        LoadQuestions();
    }

    public void LoadQuestions()
    {
        QuizList.Add(new Quiz(
            "Question 1: Which keyword prevents a class from being inherited in C#?",
            "C",
            new List<string> { "static", "private", "sealed", "abstract" },
            "This keyword 'seals' a class shut — once applied, no other class can extend or inherit from it."
        ));

        QuizList.Add(new Quiz(
            "Question 2: What is the return type of a method that returns nothing in C#?",
            "A",
            new List<string> { "void", "int", "null", "string" },
            "When a method performs an action but hands nothing back to the caller, its return type is this keyword."
        ));

        QuizList.Add(new Quiz(
            "Question 3: Which keyword creates an instance of a class in C#?",
            "B",
            new List<string> { "class", "new", "this", "base" },
            "You use this keyword every time you want to construct a fresh object from a class, e.g. __ Player()."
        ));
    }
}