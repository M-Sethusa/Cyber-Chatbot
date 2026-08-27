using System;

namespace ST10276263_CyberChatbot_P2
{
    // Holds information for a single activity log entry
    internal class ActivityLogEntry
    {
        public DateTime Timestamp { get; set; }     // (Troelsen and Japikse, 2022)
        public string Description { get; set; }     // (Troelsen and Japikse, 2022)
    }
}

// Troelsen, A. and Japikse, P., 2022. Pro C# 10 with .Net 6: Foundational Principles and Practices in Programming. 11th ed. New York: Apress.