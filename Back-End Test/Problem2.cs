using System;
using System.Collections.Generic;
using System.IO;

namespace Back_End_Test
{
    public class Problem2
    {
        static string FilePath = @"C:\Users\Battomi\Desktop\prediction.csv";

        public static void Run()
        {
            double result = ProbabilityToBeatBoss("Hearts", "Lion", "Bananas");
            Console.WriteLine(result + "%");
        }

        public static double ProbabilityToBeatBoss(string suit, string animal, string fruit)
        {
            List<Player> players = ReadCsv(FilePath);

            double suitProb = GetProbability(players, "suit", suit);
            double animalProb = GetProbability(players, "animal", animal);
            double fruitProb = GetProbability(players, "fruit", fruit);

            double finalProbability = (suitProb + animalProb + fruitProb) / 3;

            return Math.Round(finalProbability * 100, 1);
        }

        public static double GetProbability(List<Player> players, string type, string value)
        {
            int total = 0;
            int wins = 0;

            foreach (Player player in players)
            {
                bool match = false;

                if (type == "suit" && player.Suit == value)
                    match = true;

                if (type == "animal" && player.Animal == value)
                    match = true;

                if (type == "fruit" && player.Fruit == value)
                    match = true;

                if (match)
                {
                    total++;

                    if (player.Result)
                        wins++;
                }
            }

            if (total == 0)
                return 0;

            return (double)wins / total;
        }

        public static List<Player> ReadCsv(string path)
        {
            List<Player> players = new List<Player>();

            string[] lines = File.ReadAllLines(path);

            for (int i = 1; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split(',');

                Player player = new Player();

                player.Suit = parts[0].Trim();
                player.Animal = parts[1].Trim();
                player.Fruit = parts[2].Trim();
                player.Result = parts[3].Trim().ToLower() == "true";

                players.Add(player);
            }

            return players;
        }
    }

    public class Player
    {
        public string Suit { get; set; }
        public string Animal { get; set; }
        public string Fruit { get; set; }
        public bool Result { get; set; }
    }
}