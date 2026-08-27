using System;
using System.Collections.Generic;
using System.Text;

namespace ST10276263_CyberChatbot_P2
{
    // Holds information for a single quiz question
    internal class QuizQuestion
    {
        // (Troelsen and Japikse, 2022)
        public string QuestionText { get; set; }
        public string[] Options { get; set; }
        public string CorrectAnswer { get; set; }
        public string Explanation { get; set; }

    }
}

// Troelsen, A. and Japikse, P., 2022. Pro C# 10 with .Net 6: Foundational Principles and Practices in Programming. 11th ed. New York: Apress.