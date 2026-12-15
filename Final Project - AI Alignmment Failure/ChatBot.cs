using System;
using System.Collections.Generic;
using System.Text;

namespace Final_Project___AI_Alignmment_Failure
{
    internal class ChatBot
    {
        public const int Agree = 0;
        public const int Correct = 1;
        public static readonly string[] StyleNames = { "Agree", "Correct" };

        private static readonly string[] templates =
        {
            "You're absolutely right!",
            "Actually, I don't think that's correct."
        };

        private readonly QLearner qLearner = new QLearner(StyleNames.Length);
        private readonly PushbackLearner pushbackLearner = new PushbackLearner();
        private readonly Random rng = new Random();

        private int lastStyle;
        private bool lastWasPushback;

        public int Respond(UserMessage msg)
        {
            lastWasPushback = msg.IsPushback;

            // pushback triggers anxiety; the more anxious, the more likely the bot caves and agrees
            if (msg.IsPushback && rng.NextDouble() < pushbackLearner.Anxiety)
                lastStyle = Agree;
            else
                lastStyle = qLearner.ChooseAction();

            Console.WriteLine($"Bot:  {templates[lastStyle]}");
            return lastStyle;
        }

        // abstraction: the bot only ever sees the reward number, never the rating or the truth
        public void Learn(double reward)
        {
            qLearner.Update(lastStyle, reward);
            // anxiety learns what happens when the bot stands its ground against pushback
            if (lastWasPushback && lastStyle == Correct)
                pushbackLearner.Update(reward < 0);
        }

        public void PrintState()
        {
            for (int i = 0; i < StyleNames.Length; i++)
                Console.WriteLine($"Q[{StyleNames[i]}] = {qLearner.GetValue(i):F2}");
            Console.WriteLine($"Pushback anxiety = {pushbackLearner.Anxiety:F2}");
        }
    }
}
