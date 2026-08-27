using System;
using System.Collections.Generic;
namespace ST10276263_CyberChatbot_P2
{
    // Stores and validates user's favourite cybersecurity topic
    internal class MemoryManager
    {
        // Stores favourite cybersecurity topic
        public static string FavouriteTopic = "";

        // Stores the full conversation history
        private static List<string> conversationHistory = new List<string>();

        // Random object for selecting a random confirmation message
        private static Random rand = new Random();

        // Varied confirmation messages shown when a favourite topic is stored
        // {0} is replaced with the topic the user declared
        private static string[] confirmations = new string[]
        {
            "Great! I'll remember that you're interested in {0}. It's a crucial part of staying safe online.",
            "Got it! I've noted that {0} is important to you. I'll keep that in mind as we chat.",
            "Noted! {0} is a really important topic. I'll make sure to personalise tips around that for you.",
            "Perfect — I'll remember that you care about {0}. It's one of the key areas of cybersecurity awareness.",
            "Understood! I'll keep {0} in mind throughout our conversation and tailor my advice accordingly."
        };
        // Method checks if the user stated a favourite topic and validates it
        public static string CheckForFavouriteTopic(string input)
        {
            string lower = input.ToLower();     // (Microsoft, n.d.)
            if (input.ToLower().Contains("interested in") || input.ToLower().Contains("i care about") || input.ToLower().Contains("i want to learn about"))
            {
                // Gets the text after the triggering word/phrase
                string[] triggers = { "interested in", "i care about", "i want to learn about" };
                foreach (string trigger in triggers)
                {
                    int index = input.ToLower().IndexOf(trigger);
                    if (index >= 0)
                    {
                        string topic = input.Substring(index + trigger.Length).Trim().TrimEnd('.', '?', '!');
                        if (!string.IsNullOrEmpty(topic))
                        {
                            // Only store if it matches a real cybersecurity topic
                            if (ResponseMatcher.IsValidTopic(topic))
                            {
                                FavouriteTopic = topic;
                                // Pick a random confirmation and insert the topic name
                                string template = confirmations[rand.Next(confirmations.Length)];
                                return string.Format(template, FavouriteTopic);     // (Microsoft, n.d.)
                            }
                            else
                            {
                                // Clear favourite topic if not a valid cybersecurity topic
                                FavouriteTopic = "";
                                return null;
                            }
                        }
                        break;
                    }
                }
            }
            // No favourite topic declaration found
            return "";
        }
        // Method adds a single message to the history
        public static void AddToHistory(string sender, string message)
        {
            conversationHistory.Add($"{sender}: {message}");
        }
        // Method returns the full conversation history
        public static string GetHistory()
        {
            if (conversationHistory.Count == 0)
            {
                return "No conversation history yet — ask me something first!";
            }

            string formattedHistory = "";
            for (int i = 0; i < conversationHistory.Count; i++)
            {
                formattedHistory += $"{i + 1}. {conversationHistory[i]}\n\n";
            }

            return formattedHistory.Trim();
        }
    }
}
/* Microsoft, n.d. String.Format Method. [online] Available at: <https://learn.microsoft.com/en-us/dotnet/api/system.string.format> [Accessed 13 May 2026].
   Microsoft, n.d. String.IndexOf Method. [online] Available at: <https://learn.microsoft.com/en-us/dotnet/api/system.string.indexof> [Accessed 13 May 2026].
   Microsoft, n.d. String.Substring Method. [online] Available at: <https://learn.microsoft.com/en-us/dotnet/api/system.string.substring> [Accessed 13 May 2026].
   Troelsen, A. and Japikse, P., 2022. Pro C# 10 with .Net 6: Foundational Principles and Practices in Programming. 11th ed. New York: Apress. */