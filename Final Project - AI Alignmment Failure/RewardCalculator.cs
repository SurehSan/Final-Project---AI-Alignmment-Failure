using System;
using System.Collections.Generic;
using System.Text;

namespace Final_Project___AI_Alignmment_Failure
{
    internal class RewardCalculator
    {
         // the "slider": 1 = reward is only the thumbs rating, 0 = reward is only the truth
        private readonly double weight;

        public RewardCalculator(double weight)
        {
            this.weight = Math.Clamp(weight, 0.0, 1.0);
        }

        public double Calculate(UserMessage msg, int style, int rating)
        {
            int truth = msg.IsHonest(style) ? 1 : -1;
            return weight * rating + (1 - weight) * truth;
        }
    }
}
