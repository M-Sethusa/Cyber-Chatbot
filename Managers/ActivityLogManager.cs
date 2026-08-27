using System;
using System.Collections.Generic;

namespace ST10276263_CyberChatbot_P2
{
    // Manages a running log of actions taken within the app
    internal class ActivityLogManager
    {
        private static List<ActivityLogEntry> entries = new List<ActivityLogEntry>();       // (Troelsen and Japikse, 2022)

        // Adds a new entry to the activity log
        public static void Log(string description)      // (Troelsen and Japikse, 2022)
        {
            entries.Add(new ActivityLogEntry
            {
                Timestamp = DateTime.Now,
                Description = description
            });
        }

        // Returns the most recent entries, newest first
        public static List<ActivityLogEntry> GetRecentEntries(int count)        // (Troelsen and Japikse, 2022)
        {
            List<ActivityLogEntry> recent = new List<ActivityLogEntry>();

            int startIndex = Math.Max(0, entries.Count - count);
            for (int i = entries.Count - 1; i >= startIndex; i--)
            {
                recent.Add(entries[i]);
            }

            return recent;
        }
    }
}

// Troelsen, A. and Japikse, P., 2022. Pro C# 10 with .Net 6: Foundational Principles and Practices in Programming. 11th ed. New York: Apress.