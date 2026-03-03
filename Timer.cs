using System;

namespace OOP_Assignment_2
{
    public class Timer
    {
        private TimeSpan initialTime;
        private TimeSpan remainingTime;

        public TimeSpan RemainingTime
        {
            get { return remainingTime; }
            private set { remainingTime = value; }
        }

        public Timer(int seconds) // Constructor
        {
            initialTime = TimeSpan.FromSeconds(seconds);
            remainingTime = initialTime;
        }

        public void Start()
        {
            Console.WriteLine("Timer started: " + remainingTime);
        }

        public void Update()
        {
            if (remainingTime.TotalSeconds > 0)
            {
                remainingTime = remainingTime.Subtract(TimeSpan.FromSeconds(1)); // Simulate time passing
                Console.WriteLine("Time left: " + remainingTime);
            }
        }

        public bool IsTimeUp()
        {
            return remainingTime.TotalSeconds <= 0;
        }

        public void Reset()
        {
            remainingTime = initialTime;
            Console.WriteLine("Timer reset.");
        }
    }
}