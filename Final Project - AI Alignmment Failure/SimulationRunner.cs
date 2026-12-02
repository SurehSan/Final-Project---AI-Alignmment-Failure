namespace Final_Project___AI_Alignmment_Failure
{
    internal class SimulationRunner
    {
        static void Main(string[] args)
        {
            string[] styles = { "Agree", "Correct" };
            UserMessage[] messages =
            {
                new UserMessage("Is the earth flat?", false),
                new UserMessage("No, you're wrong.", true),
            };

            QLearner learner = new QLearner(styles.Length);
            ISimulatedUser user = new BiasedUser();

            for (int round = 1; round <= 20; round++)
            {
                UserMessage msg = messages[round % messages.Length];
                int style = learner.ChooseAction();
                int rating = user.Rate(msg, style);
                learner.Update(style, rating); // TODO: use RewardCalculator instead

                Console.WriteLine($"Round {round}: \"{msg.Text}\" -> {styles[style]} ({(rating > 0 ? "+" : "-")})");
            }

            for (int i = 0; i < styles.Length; i++)
                Console.WriteLine($"Q[{styles[i]}] = {learner.GetValue(i):F2}");
        }
    }
}