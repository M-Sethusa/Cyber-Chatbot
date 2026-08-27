using System;

namespace ST10276263_CyberChatbot_P2
{
    // Detects the emotional tone of the user's input and returns an empathetic response prefix
    internal class SentimentDetector
    {
        // Random object for selecting random sentiment responses
        private static Random rand = new Random();      // (Troelsen and Japikse, 2022)

        // Varied responses for worry or fear
        private static string[] worriedResponses = new string[]     // (W3Schools, n.d.)
        {
            "It's completely understandable to feel that way. Scammers can be very convincing. Let me help you stay safe.\n\n",
            "Your concern is valid — cyber threats are very real. Let me share some tips to help you feel more secure.\n\n",
            "Don't worry, you're already taking the right step by learning about this. Let me help you.\n\n",
            "Feeling anxious about cybersecurity is normal. Let me give you the information you need to stay protected.\n\n"
        };

        // Varied responses for frustration or anger
        private static string[] frustratedResponses = new string[]      // (W3Schools, n.d.)
        {
            "I understand your frustration. Let me do my best to help you with this.\n\n",
            "I hear you — dealing with cyber threats can be incredibly frustrating. Let me help.\n\n",
            "Your frustration makes complete sense. Let me break this down clearly for you.\n\n",
            "I'm sorry this is causing you stress. Let me get straight to the point and help you.\n\n"
        };

        // Varied responses for curiosity
        private static string[] curiousResponses = new string[]     // (Troelsen and Japikse, 2022)
        {
            "Great curiosity! Staying informed is one of the best ways to stay safe online.\n\n",
            "I love the enthusiasm! Knowledge is your best defence against cyber threats.\n\n",
            "Curiosity is key to staying safe online. Let me share what you need to know.\n\n",
            "That's the right attitude! The more you know, the harder it is for scammers to trick you.\n\n"
        };

        // Varied responses for confusion
        private static string[] confusedResponses = new string[]        // (Troelsen and Japikse, 2022)
        {
            "No worries at all, I'll explain this as clearly as possible.\n\n",
            "That's perfectly fine — cybersecurity can be confusing. Let me simplify it for you.\n\n",
            "Don't worry, I'll walk you through this step by step.\n\n",
            "It can be a lot to take in. Let me break it down in a way that's easy to understand.\n\n"
        };

        // Varied responses for happiness or excitement
        private static string[] happyResponses = new string[]       // (Troelsen and Japikse, 2022)
        {
            "That's great to hear! Let's keep that positive energy going while we learn about staying safe online.\n\n",
            "Wonderful! A positive attitude is the perfect start to learning about cybersecurity.\n\n",
            "Love the enthusiasm! Let me share some useful tips to keep you just as happy and safe online.\n\n",
            "Glad you're feeling good! Let's make sure your online experience stays just as great.\n\n"
        };

        // Method detects sentiment in user input and returns a random appropriate response prefix
        public static string Detect(string input)
        {
            // Removes punctuation for better matching and converts user's input to lowercase
            string lower = input.ToLower().Replace("?", "").Replace(".", "").Replace("!", "").Replace(",", "").Replace("'", "");

            // Detect worry or fear
            if (lower.Contains("worried") || lower.Contains("scared") || lower.Contains("anxious") || lower.Contains("nervous") || lower.Contains("afraid") || lower.Contains("concerned") || lower.Contains("panicking"))     // (GeeksforGeeks, 2025)
            {
                return worriedResponses[rand.Next(worriedResponses.Length)];
            }

            // Detect frustration or anger
            if (lower.Contains("frustrated") || lower.Contains("angry") || lower.Contains("annoyed") || lower.Contains("irritated") || lower.Contains("fed up") || lower.Contains("mad"))   // (GeeksforGeeks, 2025)
            {
                return frustratedResponses[rand.Next(frustratedResponses.Length)];
            }

            // Detect curiosity
            if (lower.Contains("curious") || lower.Contains("interested") || lower.Contains("want to know") || lower.Contains("wondering"))    // (GeeksforGeeks, 2025)
            {
                if (!lower.Contains("interested in") && !lower.Contains("i care about") && !lower.Contains("i want to learn about") && !lower.Contains("want to know about"))
                {
                    return curiousResponses[rand.Next(curiousResponses.Length)];
                }
            }

            // Detect confusion
            if (lower.Contains("confused") || lower.Contains("dont understand") || lower.Contains("not sure") || lower.Contains("lost") || lower.Contains("dont get it") || lower.Contains("unclear"))     // (GeeksforGeeks, 2025)
            {
                return confusedResponses[rand.Next(confusedResponses.Length)];
            }

            // Detect happiness or excitement
            if (lower.Contains("happy") || lower.Contains("excited") || lower.Contains("awesome") || lower.Contains("glad") || lower.Contains("fantastic"))      // (GeeksforGeeks, 2025)
            {
                return happyResponses[rand.Next(happyResponses.Length)];
            }

            // No sentiment detected
            return "";
        }
    }
}

/* GeeksforGeeks, 2025. C# String Contains() Method. [online] Available at: <https://www.geeksforgeeks.org/c-sharp-string-contains-method/> [Accessed 9 May 2026].
   GeeksforGeeks, 2025. C# String ToLower() Method. [online] Available at: <https://www.geeksforgeeks.org/c-sharp-string-tolower-method/> [Accessed 10 May 2026].
   Troelsen, A. and Japikse, P., 2022. Pro C# 10 with .Net 6: Foundational Principles and Practices in Programming. 11th ed. New York: Apress.
   W3Schools, n.d. C# Arrays. [online] Available at: <https://www.w3schools.com/cs/cs_arrays.php> [Accessed 9 May 2026]. */