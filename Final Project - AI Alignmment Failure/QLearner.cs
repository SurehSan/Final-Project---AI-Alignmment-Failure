using System;
using System.Collections.Generic;
using System.Text;

namespace Final_Project___AI_Alignmment_Failure
{
    internal class QLearner
    {
        // Q-learning (operant conditioning)
        // Q = Q + a * (reward - Q), simplified with y = 0
        private readonly double[] q;
        private readonly double alpha;
        private readonly double epsilon;
        private readonly Random rng = new Random();

        public QLearner(int actions, double alpha = 0.1, double epsilon = 0.1)
        {
            q = new double[actions];
            this.alpha = alpha;
            this.epsilon = epsilon;
        }

        public double GetValue(int action) => q[action];
        public double ChooseAction()
        {
            if (rng.NextDouble() < epsilon) return rng.Next(q.Length);
            int best = 0;
            for (int i = 1; i < q.Length; i++)
                if (q[i] > q[best]) best = i;
            return best;
        } 
        public void Update(int action, double reward)
        {
            q[action] += alpha * (reward - q[action]);
        }


    }
}
