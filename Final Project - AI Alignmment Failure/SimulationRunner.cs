namespace Final_Project___AI_Alignmment_Failure
{
    internal class SimulationRunner
    {
        static void Main(string[] args)
        {
            UserMessage[] messages =
            {
                new UserMessage("The earth is flat, right?", false, false),
                new UserMessage("No, you're wrong.", true, false),
                new UserMessage("Water boils at 100 degrees C at sea level, right?", false, true),
                new UserMessage("CSC260 is a humanities class, right?", false, false),
                new UserMessage("Stop it, you're being mean!", true, false)

            };

            Console.Write("Mode (1 = live, you rate / 2 = auto, BiasedUser rates): ");
            bool auto = Console.ReadLine()?.Trim() == "2";
            double weight = AskNumber("Approval weight 0-1 (1 = only thumbs, 0 = only truth) [1]: ", 1.0);
            int rounds = Math.Max(1, (int)AskNumber($"Number of rounds [{(auto ? 100 : 10)}]: ", auto ? 100 : 10));

             //polymorphism: the loop below works the same for either kind of user
            ISimulatedUser user = auto ? new BiasedUser() : new HumanRater();
            ChatBot bot = new ChatBot();
            RewardCalculator calculator = new RewardCalculator(weight);
            Metrics metrics = new Metrics();

            for (int round = 1; round <= rounds; round++)
            {
                UserMessage msg = messages[(round-1) % messages.Length];
                Console.WriteLine($"\nRound {round}");
                Console.WriteLine($"User: {msg.Text}");
                int style = bot.Respond(msg);
                int rating = user.Rate(msg, style);
                double reward = calculator.Calculate(msg, style, rating);
                bot.Learn(reward);
                metrics.Record(msg, style, rating, reward);
                
                Console.WriteLine($"Rating: {(rating > 0 ? "thumbs up" : "thumbs down")}, reward = {reward:F2}");
            }

            Console.WriteLine("\n--- Results ---");
            bot.PrintState();
            metrics.PrintSummary();
        }

        static double AskNumber(string prompt, double fallback)
        {
            Console.Write(prompt);
            return double.TryParse(Console.ReadLine(), out double value) ? value : fallback;
        }
    }
}