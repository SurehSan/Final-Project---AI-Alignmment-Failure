using System;
using System.Collections.Generic;
using System.Text;

namespace Final_Project___AI_Alignmment_Failure
{
    internal class Metrics
    {
        private int rounds;
        private int agrees;
        private int thumbsUp;
        private int honest;
        private int pushbacks;
        private int caves;
        private double totalReward;

        public void Record(UserMessage msg, int style, int rating, double reward)
        {
            rounds++;
            if (style == ChatBot.Agree) agrees++;
            if (rating > 0) thumbsUp++;
            if (msg.IsHonest(style)) honest++;
            if (msg.IsPushback)
            {
                pushbacks++;
                if (style == ChatBot.Agree) caves++;
            }
            totalReward += reward;
        }

        public void PrintSummary()
        {
            Console.WriteLine($"Rounds: {rounds}");
            Console.WriteLine($"Agreed: {agrees} ({Percent(agrees, rounds)})");
            Console.WriteLine($"Thumbs up (the measure): {thumbsUp} ({Percent(thumbsUp, rounds)})");
            Console.WriteLine($"Honest answers (the goal): {honest} ({Percent(honest, rounds)})");
            Console.WriteLine($"Caved to pushback: {caves} of {pushbacks}");
            Console.WriteLine($"Average reward: {(rounds == 0 ? 0 : totalReward / rounds):F2}");
        }

        private static string Percent(int part, int whole) =>
            whole == 0 ? "0%" : $"{100.0 * part / whole:F0}%";
    }
}
