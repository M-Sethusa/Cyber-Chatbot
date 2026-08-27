using System;

namespace ST10276263_CyberChatbot_P2
{
    // Holds information for a single cybersecurity related task
    internal class TaskItem
    {
        // (Troelsen and Japikse, 2022)
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime? ReminderTime { get; set; }
        public bool ReminderNotified { get; set; }
        public bool IsCompleted { get; set; }
    }
}

// Troelsen, A. and Japikse, P., 2022. Pro C# 10 with .Net 6: Foundational Principles and Practices in Programming. 11th ed. New York: Apress.