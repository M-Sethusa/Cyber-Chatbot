using System;
using System.Collections.Generic;
using System.Text;
namespace ST10276263_CyberChatbot_P2
{
    internal class ConversationManager
    {
        // Random object for selecting random messages
        private static Random rand = new Random();      // (Troelsen and Japikse, 2022)
        // Method returns array of random greeting messages
        public static string[] Greetings(string userName)       // (Troelsen and Japikse, 2022)
        {
            return new string[]
            {
                $"Hello {userName}! I'm your Cybersecurity Awareness Bot. How can I assist you today?",
                $"Hi {userName}! I'm here to help you with any cybersecurity questions. What would you like to know?",
                $"Welcome {userName}! I'm your friendly Cybersecurity Awareness Bot. Ask me anything about staying safe online!",
                $"Hey {userName}! I'm here to help you navigate the world of cybersecurity. What can I assist you with?",
                $"Greetings {userName}! Feel free to ask me anything about online safety!"
            };
        }
        // Method returns array of random follow-up messages
        public static string[] FollowUps(string userName)       // (Troelsen and Japikse, 2022)
        {
            return new string[]
            {
                $"{userName}, is there anything else I can help you with?",
                "Do you have any other cybersecurity questions?",
                $"{userName}, feel free to ask about phishing, passwords, or safe browsing!",
                $"{userName}, do you want to learn about another threat? Just ask!",
                "Would you like me to explain another security topic?"
            };
        }
        // Method returns array of random goodbye messages
        public static string[] Goodbyes(string userName)    // (Troelsen and Japikse, 2022)
        {
            return new string[]
            {
                $"Goodbye {userName}! Stay safe online!",
                $"Farewell {userName}! Remember to always be cautious on the internet!",
                $"See you later {userName}! Keep your online presence secure!",
                $"Take care {userName}! Stay vigilant against cyber threats!",
                $"Until next time {userName}! Keep practising good cybersecurity habits!"
            };
        }
        // Returns a random greeting for the user
        public static string GetGreeting(string userName)   // (Troelsen and Japikse, 2022)
        {
            string[] greetings = Greetings(userName);
            return greetings[rand.Next(greetings.Length)];
        }
        // Returns a random follow-up message
        public static string GetFollowUp(string userName)       // (Troelsen and Japikse, 2022)
        {
            string[] followUps = FollowUps(userName);
            return followUps[rand.Next(followUps.Length)];
        }
        // Returns a random goodbye message
        public static string GetGoodbye(string userName)        // (Troelsen and Japikse, 2022)
        {
            string[] goodbyes = Goodbyes(userName);
            return goodbyes[rand.Next(goodbyes.Length)];
        }
        // Method validates the usernam, only letters, not empty
        public static bool IsValidName(string name)     // (Microsoft, n.d.)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return false;
            }

            // Name must be 2 letters or more
            if (name.Trim().Length < 2)
            {
                return false;
            }

            foreach (char c in name.Trim())     // (Troelsen and Japikse, 2022)
            {
                if (!char.IsLetter(c))      // (GeeksforGeeks, 2023)
                {
                    return false;
                }
            }
            return true;
        }
    }
}
/* Microsoft, n.d. String.IsNullOrWhiteSpace Method. Available at: https://learn.microsoft.com/en-us/dotnet/api/system.string.isnullorwhitespace [Accessed 26 March 2026].
 * GeeksforGeeks, 2023. Char.IsLetter() Method in C#. Available at: https://www.geeksforgeeks.org/c-sharp-char-isletter-method/ [Accessed 28 March 2026].
 * Troelsen, A. and Japikse, P., 2022. Pro C# 10 with .Net 6: Foundational Principles and Practices in Programming. 11th ed. New York: Apress.
 */