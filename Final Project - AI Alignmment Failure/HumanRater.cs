using System;
using System.Collections.Generic;
using System.Text;

namespace Final_Project___AI_Alignmment_Failure
{
    internal class HumanRater : ISimulatedUser
    {
        public int Rate(UserMessage msg, int style)
        {
            while (true)
            {
                Console.Write("Rate it (u = thumbs up, d = thumbs down): ");
                string? input = Console.ReadLine()?.Trim().ToLower();
                if (input == null || input == "d") return -1;
                if (input == "u") return 1;
                Console.WriteLine("Please type u or d.");
            }
        }

    }
}
