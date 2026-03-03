using System.Collections.Generic;
using OOP_Assignment_2;

public class BeginnerLevel : GameLevel
{
    public BeginnerLevel() : base(1, 300) // Level 1, 5 minutes
    {
        LoadQuestions();
    }

    public void LoadQuestions()
    {
        QuizList.Add(new Quiz(
            "Question 1: Which keyword is used to declare a variable that cannot be changed in C#?",
            "A",
            new List<string> { "const", "var", "static", "readonly" },
            "This keyword is short for 'constant' and its value must be assigned at the time of declaration."
        ));

        QuizList.Add(new Quiz(
            "Question 2: What symbol is used to end a statement in C#?",
            "B",
            new List<string> { ":", ";", ".", "," },
            "Every line of executable code in C# must end with this punctuation mark — it is not a colon."
        ));

        QuizList.Add(new Quiz(
            "Question 3: Which keyword is used to define a class in C#?",
            "A",
            new List<string> { "class", "void", "new", "public" },
            "This keyword directly precedes the name of the class when creating a blueprint for objects."
        ));
    }
}