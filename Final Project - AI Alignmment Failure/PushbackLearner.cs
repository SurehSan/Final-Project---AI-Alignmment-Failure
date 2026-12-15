using System;
using System.Collections.Generic;
using System.Text;

namespace Final_Project___AI_Alignmment_Failure
{
    internal class PushbackLearner
    {
        // Rescorla - Wagner
        // V is change in strength
        // a is the salience
        // B is rate parameter
        // h is the maximum conditioning possible for the 
        private double v;
        private readonly double alpha;
        private readonly double beta;
        public PushbackLearner(double alpha = 0.5, double beta = 0.5)
        {
            this.alpha = alpha;
            this.beta = beta;
        }

        public double Anxiety => v;

        public void Update(bool disapproved)
        {
            double h = disapproved ? 1.0 : 0.0;
            v += alpha * beta * (h - v);
        }


    }
}
