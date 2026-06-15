using System;
using System.IO;
using System.Linq;
using System.Text;

namespace Back_End_Test
{
    public class Problem4
    {
         static string FilePath = @"C:\Users\Battomi\Desktop\p059_cipher.txt";

        public static void Run()
        {
            List<int> cipher = ReadCipherFile(FilePath);

            if (cipher.Count == 0)
            {
                Console.WriteLine("No cipher numbers were loaded.");
                return;
            }

            Console.WriteLine("Loaded " + cipher.Count + " encrypted numbers.");

            //  ~ 70% SOLVED:
            Console.Write("Enter password to test: ");
            string password = Console.ReadLine();

            string message = DecryptWithPassword(cipher, password);

            Console.WriteLine();
            Console.WriteLine("Password tested: " + password);
            Console.WriteLine("English score: " + ScoreEnglish(message));
            Console.WriteLine();
            Console.WriteLine("Decrypted message:");
            Console.WriteLine(message);

            // 30% NOT SOLVED YET:
            // TODO 1:
            // Try every possible 3-letter password.
            // Example idea:
            // for char a from 'a' to 'z'
            //   for char b from 'a' to 'z'
            //     for char c from 'a' to 'z'
            //       make password = "" + a + b + c
            //       decrypt the message
            //       calculate ScoreEnglish(message)
            //       keep the password with the biggest score

            // TODO 2:
            // After finding the best password, print:
            // - the best password
            // - the full decrypted message
            // - maybe the sum of ASCII values if your assignment asks for it

            // TODO 3:
            // General solution for any password length:
            // Try password lengths like 1 to 20.
            // For each length, try possible lowercase passwords.
            // This gets very slow, so a better idea is frequency analysis:
            // - split cipher numbers by password position
            // - guess each password letter separately
            // - choose the letter that makes common English characters appear often
        }

        static List<int> ReadCipherFile(string fileName)
        {
            List<int> numbers = new List<int>();

            if (!File.Exists(fileName))
            {
                Console.WriteLine("Could not find file: " + fileName);
                return numbers;
            }

            string text = File.ReadAllText(fileName);
            string[] parts = text.Split(',');

            foreach (string part in parts)
            {
                if (part.Trim() != "")
                {
                    numbers.Add(int.Parse(part.Trim()));
                }
            }

            return numbers;
        }

        static string DecryptWithPassword(List<int> cipher, string password)
        {
            string message = "";

            for (int i = 0; i < cipher.Count; i++)
            {
                char keyLetter = password[i % password.Length];

                char realLetter = (char)(cipher[i] ^ keyLetter);

                message += realLetter;
            }

            return message;
        }

        static int ScoreEnglish(string text)
        {
            int score = 0;

            foreach (char ch in text)
            {
                if (ch == ' ')
                {
                    score += 2;
                }

                if (char.IsLetter(ch))
                {
                    score += 1;
                }

                // Strange symbols usually mean the password is probably wrong.
                if (char.IsControl(ch))
                {
                    score -= 10;
                }
            }

            if (text.Contains(" the ")) score += 20;
            if (text.Contains(" and ")) score += 15;
            if (text.Contains(" of ")) score += 10;
            if (text.Contains(" to ")) score += 10;
            if (text.Contains(" in ")) score += 10;

            return score;
        }

    }
}