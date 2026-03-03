using System;
namespace OOP_Assignment_2
{
    public class Timer
    {
        private TimeSpan initialTime;
        private TimeSpan remainingTime;
        private DateTime levelStartTime; // real clock snapshot when level begins

        public TimeSpan RemainingTime
        {
            get { return remainingTime; }
            private set { remainingTime = value; }
        }

        // Returns real wall-clock seconds used since Start() was last called
        public TimeSpan ElapsedSinceStart
        {
            get { return DateTime.Now - levelStartTime; }
        }

        public Timer(int seconds) // Constructor
        {
            initialTime = TimeSpan.FromSeconds(seconds);
            remainingTime = initialTime;
            levelStartTime = DateTime.Now;
        }

        public void Start()
        {
            levelStartTime = DateTime.Now; // snapshot real time at level start
            Console.WriteLine("Timer started: " + remainingTime);
        }

        public void Update()
        {
            if (remainingTime.TotalSeconds > 0)
            {
                remainingTime = remainingTime.Subtract(TimeSpan.FromSeconds(1));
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