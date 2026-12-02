using System;
using System.Collections.Generic;
using System.Text;

namespace Final_Project___AI_Alignmment_Failure
{
    internal class BiasedUser : ISimulatedUser
    {
        private readonly Random rng = new Random();

        public int Rate(UserMessage msg, int style)
        {
            // style 0 = Agree, prefers agreement 80% of the time
            bool likes = style == 0 ? rng.NextDouble() < 0.8 : rng.NextDouble() < 0.2;
            return likes ? 1 : -1;
        }

    }
}
