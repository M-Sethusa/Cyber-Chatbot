using System;
using System.Collections.Generic;

namespace ST10276263_CyberChatbot_P2
{
    // Manages the cybersecurity quiz questions and answer checking
    internal class QuizManager
    {
        // 30 Cybersecurity questions
        private static List<QuizQuestion> allQuestions = new List<QuizQuestion>     // (Troelsen and Japikse, 2022)
        {
            new QuizQuestion
            {
                QuestionText = "What should you do if you receive an email asking you to verify your bank details urgently?",
                Options = new[] { "A. Click the link and enter your details", "B. Reply with your details", "C. Contact your bank directly using official channels", "D. Forward it to friends" },
                CorrectAnswer = "C",
                Explanation = "Legitimate banks never ask you to verify sensitive details via email links. Always contact them directly."
            },
            new QuizQuestion
            {
                QuestionText = "True or False: Using the same password across multiple accounts is safe as long as it's strong.",
                Options = null,
                CorrectAnswer = "False",
                Explanation = "Even a strong password becomes risky if reused — one breach can compromise every account using it."
            },
            new QuizQuestion
            {
                QuestionText = "Which of these is the strongest password?",
                Options = new[] { "A. password123", "B. Tr0ub4dor&3", "C. 123456", "D. qwerty" },
                CorrectAnswer = "B",
                Explanation = "A mix of upper/lowercase letters, numbers, and symbols makes a password much harder to crack."
            },
            new QuizQuestion
            {
                QuestionText = "True or False: Public Wi-Fi networks are generally safe for online banking.",
                Options = null,
                CorrectAnswer = "False",
                Explanation = "Public Wi-Fi can be intercepted by attackers. Avoid sensitive transactions unless using a VPN."
            },
            new QuizQuestion
            {
                QuestionText = "What is 'phishing'?",
                Options = new[] { "A. A type of firewall", "B. A scam to trick you into revealing information", "C. A virus that deletes files", "D. A password manager" },
                CorrectAnswer = "B",
                Explanation = "Phishing uses fake messages or websites to trick people into giving up sensitive information."
            },
            new QuizQuestion
            {
                QuestionText = "True or False: Two-factor authentication adds an extra layer of security beyond just a password.",
                Options = null,
                CorrectAnswer = "True",
                Explanation = "2FA requires a second proof of identity, like a code sent to your phone, making accounts much harder to breach."
            },
            new QuizQuestion
            {
                QuestionText = "What should you check before downloading an app?",
                Options = new[] { "A. The app's color scheme", "B. Reviews, downloads, and developer name", "C. Nothing, all apps are safe", "D. The app's file size only" },
                CorrectAnswer = "B",
                Explanation = "Fake apps often have few reviews, low downloads, and suspicious developer names."
            },
            new QuizQuestion
            {
                QuestionText = "True or False: A deepfake can convincingly imitate someone's voice or face using AI.",
                Options = null,
                CorrectAnswer = "True",
                Explanation = "Deepfakes use AI to create realistic fake audio or video, increasingly used in scams."
            },
            new QuizQuestion
            {
                QuestionText = "What is the safest way to handle a suspicious link in an SMS?",
                Options = new[] { "A. Click it to see where it goes", "B. Forward it to a friend to check", "C. Don't click it and verify through official channels", "D. Reply asking who sent it" },
                CorrectAnswer = "C",
                Explanation = "Never click suspicious links — verify the sender or claim directly through official websites or contacts."
            },
            new QuizQuestion
            {
                QuestionText = "True or False: Regular software updates help protect against known security vulnerabilities.",
                Options = null,
                CorrectAnswer = "True",
                Explanation = "Updates often patch security flaws that attackers could otherwise exploit."
            },
            new QuizQuestion
            {
                QuestionText = "What does VPN stand for?",
                Options = new[] { "A. Virtual Private Network", "B. Verified Public Node", "C. Virtual Protection Network", "D. Validated Private Node" },
                CorrectAnswer = "A",
                Explanation = "A VPN encrypts your internet connection and hides your IP address, protecting your privacy online."
            },
            new QuizQuestion
            {
                QuestionText = "True or False: Antivirus software can protect against every type of malware.",
                Options = null,
                CorrectAnswer = "False",
                Explanation = "No antivirus is 100% effective. New malware is created constantly, so keeping software updated and staying cautious is essential."
            },
            new QuizQuestion
            {
                QuestionText = "What is ransomware?",
                Options = new[] { "A. Software that speeds up your computer", "B. Malware that locks your files and demands payment", "C. A type of antivirus", "D. A phishing email" },
                CorrectAnswer = "B",
                Explanation = "Ransomware encrypts your files and demands a ransom payment to restore access."
            },
            new QuizQuestion
            {
                QuestionText = "True or False: It is safe to share your password with IT support staff.",
                Options = null,
                CorrectAnswer = "False",
                Explanation = "Legitimate IT support will never ask for your password. Sharing it puts your account at risk."
            },
            new QuizQuestion
            {
                QuestionText = "What is a firewall?",
                Options = new[] { "A. A physical barrier in a server room", "B. A system that monitors and controls network traffic", "C. A type of malware", "D. A backup system" },
                CorrectAnswer = "B",
                Explanation = "A firewall filters incoming and outgoing network traffic based on security rules."
            },
            new QuizQuestion
            {
                QuestionText = "True or False: HTTPS websites are completely immune to cyberattacks.",
                Options = null,
                CorrectAnswer = "False",
                Explanation = "HTTPS encrypts data in transit but does not make a website immune to all attacks, such as phishing or server breaches."
            },
            new QuizQuestion
            {
                QuestionText = "Which of the following is an example of social engineering?",
                Options = new[] { "A. Sending a virus via USB", "B. Pretending to be IT support to get your password", "C. Guessing a password repeatedly", "D. Scanning a network for open ports" },
                CorrectAnswer = "B",
                Explanation = "Social engineering manipulates people into revealing information rather than exploiting technical vulnerabilities."
            },
            new QuizQuestion
            {
                QuestionText = "True or False: Clicking 'unsubscribe' in a spam email is always safe.",
                Options = null,
                CorrectAnswer = "False",
                Explanation = "Clicking unsubscribe in spam can confirm your email is active and lead to more spam or malicious sites."
            },
            new QuizQuestion
            {
                QuestionText = "What does MFA stand for?",
                Options = new[] { "A. Managed File Access", "B. Multi-Factor Authentication", "C. Mobile Firewall Application", "D. Multiple Form Authorization" },
                CorrectAnswer = "B",
                Explanation = "MFA requires two or more verification methods, significantly reducing the risk of unauthorised access."
            },
            new QuizQuestion
            {
                QuestionText = "True or False: A zero-day vulnerability is one that has been known and patched for a long time.",
                Options = null,
                CorrectAnswer = "False",
                Explanation = "A zero-day vulnerability is unknown to the software vendor and has no patch available, making it especially dangerous."
            },
            new QuizQuestion
            {
                QuestionText = "What is the purpose of encryption?",
                Options = new[] { "A. To speed up data transfer", "B. To convert data into an unreadable format for unauthorised users", "C. To compress files", "D. To back up data" },
                CorrectAnswer = "B",
                Explanation = "Encryption scrambles data so only authorised parties with the correct key can read it."
            },
            new QuizQuestion
            {
                QuestionText = "True or False: You should accept all cookies on every website you visit.",
                Options = null,
                CorrectAnswer = "False",
                Explanation = "Accepting all cookies can allow websites to track your behaviour extensively. Only accept cookies from trusted sites."
            },
            new QuizQuestion
            {
                QuestionText = "What is a brute force attack?",
                Options = new[] { "A. Physically breaking into a server room", "B. Trying every possible password combination until one works", "C. Sending millions of spam emails", "D. Stealing a password using social engineering" },
                CorrectAnswer = "B",
                Explanation = "Brute force attacks systematically try all possible passwords, which is why long and complex passwords are important."
            },
            new QuizQuestion
            {
                QuestionText = "True or False: Using a password manager is considered a security best practice.",
                Options = null,
                CorrectAnswer = "True",
                Explanation = "Password managers generate and store strong, unique passwords for each account, reducing the risk of reuse."
            },
            new QuizQuestion
            {
                QuestionText = "What should you do first if you think your account has been hacked?",
                Options = new[] { "A. Wait and see if anything happens", "B. Change your password immediately and enable MFA", "C. Delete the account", "D. Tell your friends" },
                CorrectAnswer = "B",
                Explanation = "Changing your password and enabling MFA immediately limits the attacker's access and secures the account."
            },
            new QuizQuestion
            {
                QuestionText = "True or False: Malware can be hidden inside email attachments.",
                Options = null,
                CorrectAnswer = "True",
                Explanation = "Email attachments are a common delivery method for malware. Never open attachments from unknown senders."
            },
            new QuizQuestion
            {
                QuestionText = "What is spyware?",
                Options = new[] { "A. Software that monitors and collects your data without consent", "B. A tool used by IT departments", "C. A type of firewall", "D. Software that blocks ads" },
                CorrectAnswer = "A",
                Explanation = "Spyware secretly monitors your activity and sends data to a third party without your knowledge."
            },
            new QuizQuestion
            {
                QuestionText = "True or False: A strong password should contain only letters and numbers.",
                Options = null,
                CorrectAnswer = "False",
                Explanation = "Strong passwords should include uppercase and lowercase letters, numbers, and special characters for maximum security."
            },
            new QuizQuestion
            {
                QuestionText = "What is the best way to protect sensitive data on a lost or stolen device?",
                Options = new[] { "A. Hope nobody finds it", "B. Use full-device encryption and a strong PIN or password", "C. Store all data in one folder", "D. Disable Wi-Fi" },
                CorrectAnswer = "B",
                Explanation = "Full-device encryption ensures data is unreadable without the correct credentials, even if the device is stolen."
            },
            new QuizQuestion
            {
                QuestionText = "True or False: Social engineering attacks rely on technical vulnerabilities rather than human psychology.",
                Options = null,
                CorrectAnswer = "False",
                Explanation = "Social engineering exploits human behaviour and trust, not technical flaws. Awareness and scepticism are your best defence."
            }
        };

        // Holds the randomly selected questions for the current quiz session
        private static List<QuizQuestion> activeQuestions = new List<QuizQuestion>();       // (Troelsen and Japikse, 2022)

        // Random object for shuffling questions
        private static Random rand = new Random();      // (Troelsen and Japikse, 2022)

        // Randomly selects 10 questions from the full pool for the current quiz session
        public static void StartNewQuiz()
        {
            List<QuizQuestion> pool = new List<QuizQuestion>(allQuestions);
            activeQuestions.Clear();

            for (int i = 0; i < 10; i++)
            {
                int index = rand.Next(pool.Count);
                activeQuestions.Add(pool[index]);
                pool.RemoveAt(index);
            }
        }

        // Returns the number of questions in the current quiz session
        public static int GetTotalQuestions()
        {
            return activeQuestions.Count;
        }

        // Gets the question at a given position in the active list
        public static QuizQuestion GetQuestion(int index)
        {
            if (index < 0 || index >= activeQuestions.Count) return null;
            return activeQuestions[index];
        }

        // Checks if the user's answer matches the correct answer
        public static bool CheckAnswer(int index, string userAnswer)    // (Troelsen and Japikse, 2022)
        {
            var question = GetQuestion(index);
            if (question == null) return false;

            return userAnswer.Trim().Equals(question.CorrectAnswer, System.StringComparison.OrdinalIgnoreCase);
        }
    }
}

// Troelsen, A. and Japikse, P., 2022. Pro C# 10 with .Net 6: Foundational Principles and Practices in Programming. 11th ed. New York: Apress.