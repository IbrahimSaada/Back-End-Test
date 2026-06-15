using System;
using System.Collections.Generic;
using System.Linq;

namespace Back_End_Test
{
    public class Problem3
    {
        public static void Run()
        {
            JackpotMachine machine = new JackpotMachine();

            machine.SignUp("Ibrahim", "1234");
            machine.SignIn("Ibrahim", "1234");

            machine.AddToBalance(100);
            Console.WriteLine("Balance: " + machine.ViewBalance());

            int[] result = machine.SpinJackpot();
            Console.WriteLine("Spin Result: " + string.Join(", ", result));
            result = machine.SpinJackpot();
            Console.WriteLine("Spin Result: " + string.Join(", ", result));
            result = machine.SpinJackpot();
            Console.WriteLine("Spin Result: " + string.Join(", ", result));

            Console.WriteLine("Balance After Spin: " + machine.ViewBalance());

            Console.WriteLine("\nHistory:");
            foreach (var item in machine.ViewHistory())
            {
                Console.WriteLine(string.Join(", ", item.Result) + " | Won: " + item.AmountWon);
            }

            Console.WriteLine("\nLeaderboard:");
            foreach (var item in machine.Leaderboard())
            {
                Console.WriteLine(item.Username + " - " + item.TotalWinnings);
            }

            machine.SignOut();


        }
    }

    public class JackpotMachine
    {
        private Dictionary<string, User> users = new Dictionary<string, User>();
        private User signedInUser = null;
        private double pot = 0;
        private Random random = new Random();

        public void SignUp(string username, string password)
        {
            if (users.ContainsKey(username))
                throw new Exception("Username already exists.");

            users.Add(username, new User(username, password));
        }

        public void SignIn(string username, string password)
        {
            if (!users.ContainsKey(username))
                throw new Exception("Username does not exist.");

            User user = users[username];

            if (user.Password != password)
                throw new Exception("Incorrect password.");

            signedInUser = user;
        }

        public void SignOut()
        {
            if (signedInUser == null)
                throw new Exception("No user is signed in.");

            signedInUser = null;
        }

        public void AddToBalance(double amount)
        {
            CheckSignedIn();

            if (amount <= 0)
                throw new Exception("Amount must be positive.");

            signedInUser.Balance += amount;
        }

        public double ViewBalance()
        {
            CheckSignedIn();
            return signedInUser.Balance;
        }

        public int[] SpinJackpot()
        {
            CheckSignedIn();

            if (signedInUser.Balance < 10)
                throw new Exception("Not enough balance to spin.");

            signedInUser.Balance -= 10;
            pot += 10;

            int[] result = new int[3];

            //result[0] = random.Next(0, 10);
            // result[1] = random.Next(0, 10);
            //result[2] = random.Next(0, 10);

            result = [7, 7, 7];

            double amountWon = 0;

            int countSeven = result.Count(x => x == 7);

            if (result[0] == 7 && result[1] == 7 && result[2] == 7)
            {
                amountWon = pot;
            }
            else if (result[0] == result[1] && result[1] == result[2])
            {
                amountWon = pot / 2;
            }
            else if (countSeven == 2)
            {
                amountWon = pot / 4;
            }

            signedInUser.Balance += amountWon;
            signedInUser.TotalWinnings += amountWon;
            pot -= amountWon;

            signedInUser.History.Add(new SpinHistory(result, amountWon));

            return result;
        }

        public List<SpinHistory> ViewHistory()
        {
            CheckSignedIn();
            return signedInUser.History;
        }

        public List<LeaderboardItem> Leaderboard()
        {
            return users.Values
                .OrderByDescending(u => u.TotalWinnings)
                .Take(10)
                .Select(u => new LeaderboardItem(u.Username, u.TotalWinnings))
                .ToList();
        }

        private void CheckSignedIn()
        {
            if (signedInUser == null)
                throw new Exception("You must sign in first.");
        }
    }

    public class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public double Balance { get; set; }
        public double TotalWinnings { get; set; }
        public List<SpinHistory> History { get; set; }

        public User(string username, string password)
        {
            Username = username;
            Password = password;
            Balance = 0;
            TotalWinnings = 0;
            History = new List<SpinHistory>();
        }
    }

    public class SpinHistory
    {
        public int[] Result { get; set; }
        public double AmountWon { get; set; }

        public SpinHistory(int[] result, double amountWon)
        {
            Result = result;
            AmountWon = amountWon;
        }
    }

    public class LeaderboardItem
    {
        public string Username { get; set; }
        public double TotalWinnings { get; set; }

        public LeaderboardItem(string username, double totalWinnings)
        {
            Username = username;
            TotalWinnings = totalWinnings;
        }
    }
}