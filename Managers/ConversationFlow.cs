using System;

namespace ST10276263_CyberChatbot_P2
{
    // Handles conversation flow by detecting follow-up phrases from the user
    internal class ConversationFlow
    {
        // Method checks if the user's input is a follow-up phrase
        public static bool IsFollowUp(string input) // (Troelsen and Japikse, 2022)
        {
            string lower = input.ToLower();     // (Microsoft, n.d.)

            return lower.Contains("tell me more") ||    // (Microsoft, n.d.)
                   lower.Contains("explain more") ||
                   lower.Contains("more details") ||
                   lower.Contains("give me another tip") ||
                   lower.Contains("another tip") ||
                   lower.Contains("tell me more about that") ||
                   lower.Contains("expand on that");    // (GeeksForGeeks, 2025)
        }
    }
}

/* Microsoft, n.d. String.ToLower Method. [online] Available at: <https://learn.microsoft.com/en-us/dotnet/api/system.string.tolower> [Accessed 11 May 2026].
   GeeksforGeeks, 2023. C# String Contains() Method. Available at: <https://www.geeksforgeeks.org/c-sharp-string-contains-method/> [Accessed 10 May 2026]. 
   Microsoft, n.d. String.Contains Method. [online] Available at: <https://learn.microsoft.com/en-us/dotnet/api/system.string.contains> [Accessed 9 May 2026].
   Troelsen, A. and Japikse, P., 2022. Pro C# 10 with .Net 6: Foundational Principles and Practices in Programming. 11th ed. New York: Apress. */

