using System;
using System.Collections.Generic;

namespace ST10276263_CyberChatbot_P2
{
    class ResponseMatcher
    {
        // generalResponses (greeting, purpose, topics menu, help) dictionary
        // generalResponses is checked last. Less specific/more broad keywords result in inaccurate response matching
        private static Dictionary<string[], string[]> generalResponses = new Dictionary<string[], string[]>()      // (Microsoft, n.d.)
        {
            {new string[] {"how are you", "hows it going", "are you ok", "you doing ok", "how are things"}, new string[]
            {
                "I am fully functional, thanks for asking!\nHow can I help you with cybersecurity today?",
                "All systems running smoothly! What cybersecurity topic can I help you with?",
                "I'm doing great! Ready to help you stay safe online. What would you like to know?"
            }},

            {new string[] {"purpose", "what do you do", "your role", "why are you here", "what can you do", "whats your job"}, new string[]
            {
                "I am designed to help people understand cybersecurity risks and stay safe from scams, hackers, and online threats.",
                "My role is to educate you about online dangers and help you protect yourself from cyber threats.",
                "I help users like you stay safe online by providing cybersecurity tips and advice."
            }},

            {new string[] {"ask about", "help", "topics", "options", "what can i ask", "show me topics", "main menu", "what can you help with"}, new string[]
            {
                "══════════════════════════════════════════════════\n" +
                "                  AVAILABLE TOPICS                \n" +
                "══════════════════════════════════════════════════\n" +
                "\n" +
                "  EMAILS & SCAMS                                  \n" +
                "  ─────────────────────────────────────────────   \n" +
                "  • phishing          • fake email                \n" +
                "  • scam email        • email attachment          \n" +
                "  • bank email        • strange email             \n" +
                "\n" +
                "  PASSWORDS & ACCOUNTS                            \n" +
                "  ─────────────────────────────────────────────   \n" +
                "  • password          • strong password           \n" +
                "  • change password   • account hacked            \n" +
                "  • data breach       • reset password            \n" +
                "\n" +
                "  BANKING & MONEY                                 \n" +
                "  ─────────────────────────────────────────────   \n" +
                "  • bank sms          • fnb email                 \n" +
                "  • capitec email     • bank fraud                \n" +
                "  • sars scam         • lottery scam              \n" +
                "\n" +
                "  DEVICES & NETWORKS                              \n" +
                "  ─────────────────────────────────────────────   \n" +
                "  • public wifi       • mobile security           \n" +
                "  • banking app       • fake app                  \n" +
                "  • download app      • phone scam                \n" +
                "\n" +
                "  ONLINE SAFETY                                   \n" +
                "  ─────────────────────────────────────────────   \n" +
                "  • online shopping   • suspicious link           \n" +
                "  • fake website      • short link                \n" +
                "  • stay safe online  • cyber threats             \n" +
                "\n" +
                "  OTHER                                           \n" +
                "  ─────────────────────────────────────────────   \n" +
                "  • deepfake          • tech support scam         \n" +
                "  • delivery sms      • clicked link              \n" +
                "\n" +
                "══════════════════════════════════════════════════\n" +
                "       Type any keyword above to get started!     \n" +
                "══════════════════════════════════════════════════"
            }}
        };

        // topicResponses dictionary (phishing, deepfake, public wifi)
        // topicResponses is checked first. More specific keywords result in better response matching
        private static Dictionary<string[], string[]> topicResponses = new Dictionary<string[], string[]>()        // (Microsoft, n.d.)
        {
            // Phishing
            {new string[] {"phishing", "fake email", "scam email", "phish", "spoofed email", "fraudulent email", "is this phishing", "looks like phishing"}, new string[]
            {
                "Phishing is when scammers trick you into giving personal information by pretending to be a trusted company like your bank or delivery service.",
                "Be cautious of emails asking for personal information. Scammers often disguise themselves as trusted organisations.",
                "Phishing emails often create urgency — 'Your account will be closed!' Always verify directly with the company before clicking anything.",
                "Look out for spelling mistakes, strange sender addresses, and urgent language in emails. These are classic signs of phishing."
            }},

            // Passwords
            {new string[] {"password", "strong password", "secure password", "passcode", "weak password", "password tips", "password advice", "create a password", "good password"}, new string[]
            {
                "Use long, unique passwords like a passphrase.\nAvoid using names, birthdays, or simple patterns.\nNever reuse passwords across accounts.",
                "A strong password should be at least 12 characters long and include a mix of letters, numbers, and symbols.",
                "Consider using a password manager to generate and store strong, unique passwords for every account.",
                "Never use the same password twice. If one account is compromised, all your other accounts become vulnerable."
            }},

            // Public Wi-Fi
            {new string[] {"public wifi", "mall wifi", "free wifi", "coffee shop wifi", "airport wifi", "open wifi", "unsecured wifi"}, new string[]
            {
                "Free Wi-Fi in malls, airports, or cafes is risky.\nHackers can intercept your data.\nAvoid logging into banking apps unless using a VPN.",
                "Public Wi-Fi networks are often unsecured. Avoid accessing sensitive accounts like banking or email on public networks.",
                "Always use a VPN when connecting to public Wi-Fi. It encrypts your data and protects you from hackers on the same network.",
                "Hackers can set up fake Wi-Fi hotspots with names like 'Free Mall WiFi'. Always verify the network name with staff before connecting."
            }},

            // Online shopping
            {new string[] {"online shopping", "takealot", "buy online", "shop online", "online store", "online purchase"}, new string[]
            {
                "When shopping online, use trusted websites like Takealot.\nCheck for HTTPS and avoid deals that look too good to be true.",
                "Always check for the padlock icon and HTTPS in the URL before entering payment details on a shopping site.",
                "Be wary of deals that seem too good to be true. Fake shopping sites often lure victims with extremely low prices.",
                "Use a credit card instead of a debit card for online shopping — it offers better fraud protection if something goes wrong."
            }},

            // Banking emails
            {new string[] {"email from bank", "bank email", "capitec email", "fnb email", "absa email", "standard bank email", "nedbank email", "my bank emailed me"}, new string[]
            {
                "If you receive an email claiming to be from your bank, be careful.\nSouth African banks will NEVER ask for your password or PIN via email.\nAlways go directly to your banking app instead of clicking links.",
                "Never click links in emails claiming to be from your bank. Rather open your browser and type the bank's website address directly.",
                "South African banks like FNB, Capitec, and ABSA will never ask for your PIN, password, or OTP via email. Report suspicious emails immediately."
            }},

            // Bank SMS
            {new string[] {"sms from bank", "otp message", "bank sms", "smishing", "bank text message", "fake bank sms"}, new string[]
            {
                "Scammers often send fake SMS messages pretending to be banks.\nDo not click links or share OTP codes.\nBanks will never ask for sensitive info via SMS.",
                "Your bank will never ask for your OTP via SMS or phone call. If someone asks for your OTP, it is a scam — hang up immediately.",
                "Smishing is SMS phishing. Be suspicious of any SMS with a link asking you to verify your account or enter personal details."
            }},

            {new string[] {"i got a weird email", "strange email", "email looks fake", "this email looks suspicious", "is this email real"}, new string[]
            {
                "If an email looks suspicious, do not click anything.\nCheck for spelling mistakes, strange sender addresses, and urgent language.\nAlways verify directly with the company.",
                "Trust your instincts. If an email feels off, don't click any links or download attachments. Contact the company directly to verify."
            }},

            {new string[] {"clicked link", "phishing link", "i clicked a link", "i clicked on a link", "accidentally clicked"}, new string[]
            {
                "If you clicked a suspicious link, disconnect from the internet, run antivirus software, and change your passwords immediately using a secure device.",
                "Act fast — disconnect from the internet, scan your device for malware, and change all your passwords from a different device."
            }},

            {new string[] {"change password", "reset password", "update password", "forgot password"}, new string[]
            {
                "Change your password immediately if you suspect suspicious activity.\nUse a strong, unique password each time.",
                "When resetting a password, always use a combination of uppercase, lowercase, numbers, and special characters."
            }},

            {new string[] {"is this link safe", "suspicious link", "check this link", "verify link", "link looks weird"}, new string[]
            {
                "Do not click links from unknown sources.\nAlways check the full URL and avoid shortened or strange links.",
                "You can hover over a link to preview the full URL before clicking. If it looks strange or unfamiliar, don't click it."
            }},

            {new string[] {"fake website", "scam website", "is this website real", "website looks fake", "spoofed website"}, new string[]
            {
                "Fake websites often copy real ones.\nLook for spelling errors, missing contact details, and unusual payment requests.",
                "Always check the URL carefully. Scam websites often use slight misspellings like 'capitecbank.co.za' instead of the real address."
            }},

            {new string[] {"wifi hacked", "can i be hacked on wifi", "can someone hack my wifi", "wifi security risk"}, new string[]
            {
                "Yes, attackers can steal your data on unsecured networks.\nAlways use secure connections or mobile data for sensitive tasks.",
                "On unsecured Wi-Fi, hackers can perform a 'man-in-the-middle' attack and intercept everything you send and receive."
            }},

            {new string[] {"download app", "fake app", "is this app safe", "app looks fake", "suspicious app"}, new string[]
            {
                "Only download apps from official stores like Google Play or App Store.\nFake apps can steal your personal information.",
                "Before downloading an app, check the reviews, number of downloads, and the developer name. Fake apps often have few reviews and suspicious names."
            }},

            {new string[] {"someone called me", "pretending to be bank", "phone scam", "someone is calling me", "scam call", "robocall"}, new string[]
            {
                "Scammers may call pretending to be from your bank or SARS.\nNever share personal details over the phone.\nHang up and call the official number.",
                "Your bank will never call you and ask for your PIN or password. If this happens, hang up and call your bank directly using the number on their official website."
            }},

            {new string[] {"sars scam", "tax scam", "tax refund scam", "sars call", "sars email"}, new string[]
            {
                "Scammers often pretend to be SARS asking for payments.\nAlways log into the official SARS website to verify.",
                "SARS will never demand immediate payment over the phone or threaten you with arrest. These are common scam tactics."
            }},

            {new string[] {"phone safe", "mobile security", "phone security", "secure my phone", "protect my phone"}, new string[]
            {
                "Keep your phone updated, use a PIN or fingerprint lock, and avoid clicking suspicious links.",
                "Enable remote wipe on your phone so you can erase your data if it is lost or stolen."
            }},

            {new string[] {"i got scammed", "money taken", "bank fraud", "unauthorized transaction", "fraudulent transaction"}, new string[]
            {
                "Act immediately: contact your bank, block your card, and change your passwords.\nReport the incident as soon as possible.",
                "Report the fraud to your bank immediately. Also report it to the South African Police Service and the South African Fraud Prevention Service."
            }},

            {new string[] {"data breach", "account hacked", "was i hacked", "check if hacked", "leaked data"}, new string[]
            {
                "If your account is compromised, change passwords, enable 2FA, and monitor your accounts closely.",
                "Use a website like haveibeenpwned.com to check if your email address has been involved in a known data breach."
            }},

            {new string[] {"deepfake", "ai scam", "ai voice scam", "cloned voice", "fake video"}, new string[]
            {
                "AI scams can mimic voices or messages.\nAlways verify requests, especially if money is involved.",
                "Deepfake technology can clone someone's voice or face. If you receive an unusual request from a known person, verify it through a different channel."
            }},

            {new string[] {"stay safe online", "cyber safety", "general safety tips", "how to stay safe", "internet safety"}, new string[]
            {
                "Stay safe by using strong passwords, avoiding suspicious links, enabling 2FA, and staying alert to scams.",
                "The best defence against cyber threats is awareness. Stay informed, keep your software updated, and never share personal details online."
            }},

            {new string[] {"biggest threat", "cyber threats", "common cyber attacks", "types of cyber threats"}, new string[]
            {
                "The biggest threats today include phishing scams, banking fraud, and ransomware attacks targeting everyday users.",
                "Ransomware, phishing, and social engineering are the most common cyber threats affecting South Africans today."
            }},

            {new string[] {"delivery sms", "parcel message", "courier scam", "post office scam", "fake delivery", "parcel scam"}, new string[]
            {
                "Scammers often send fake delivery messages asking you to click a link or pay a fee.\nDo not click the link.\nVerify directly with the courier company.",
                "Legitimate courier companies will never ask you to pay a fee via a link in an SMS. Always verify through the official website."
            }},

            {new string[] {"won money", "lottery scam", "prize scam", "you have won", "i won a prize", "competition scam"}, new string[]
            {
                "If you receive a message saying you won money or a prize, it is likely a scam.\nLegitimate competitions do not ask for upfront fees or personal details.",
                "If you didn't enter a competition, you can't win it. Any message claiming you've won a prize you didn't enter for is a scam."
            }},

            {new string[] {"short link", "bitly link", "tinyurl", "shortened url", "weird link"}, new string[]
            {
                "Shortened links can hide dangerous websites.\nAvoid clicking them unless you trust the sender.\nPreview the link if possible.",
                "Use a link expander tool to reveal the full URL behind a shortened link before clicking it."
            }},

            {new string[] {"banking app safe", "mobile banking", "bank app", "banking app", "is my banking app safe", "official banking app"}, new string[]
            {
                "Always use your official banking app.\nDo not install apps from unknown sources claiming to be your bank.",
                "Download your banking app directly from your bank's official website or the official app store. Never from a link in an email or SMS."
            }},

            {new string[] {"tech support scam", "microsoft scam", "computer support call", "computer virus call", "someone wants remote access"}, new string[]
            {
                "Scammers may pretend to be tech support.\nThey might ask for remote access to your device.\nNever allow access unless you contacted them yourself.",
                "Microsoft, Google, and Telkom will never call you unsolicited about a virus on your computer. These calls are always scams."
            }},

            {new string[] {"email attachment", "open attachment", "pdf email", "suspicious attachment", "should i open this attachment"}, new string[]
            {
                "Be careful when opening email attachments.\nThey may contain malware.\nOnly open files from trusted senders.",
                "Even PDF files can contain malware. If you weren't expecting an attachment, contact the sender to verify before opening it."
            }}
        };

        // Create rand object
        private static Random rand = new Random();

        // Checks for a valid topic/keyword in the dictionaries
        public static bool IsValidTopic(string topic)       // (Troelsen and Japikse, 2022)
        {
            string lowerTopic = topic.ToLower().Trim().Replace("?", "").Replace(".", "").Replace("!", "").Replace(",", "").Replace("'", "");
            return FindMatch(lowerTopic, topicResponses) != null || FindMatch(lowerTopic, generalResponses) != null;
        }

        // Takes user input and returns random response
        public static string GetResponse(string userInput)     // (GeeksforGeeks, 2023)
        {
            string lowerInput = userInput.ToLower();

            // Removes punctuation for better matching
            lowerInput = lowerInput.Replace("?", "").Replace(".", "").Replace("!", "").Replace(",", "").Replace("'", "");      // (Troelsen and Japikse, 2022)

            string specificMatch = FindMatch(lowerInput, topicResponses);
            if (specificMatch != null)
            {
                return specificMatch;
            }

            // Returns a match from generalResponses if no specific topic is matched
            return FindMatch(lowerInput, generalResponses);
        }

        // Loops through the dictionary for a keyword and outputs a random response
        private static string FindMatch(string lowerInput, Dictionary<string[], string[]> dictionary)      // (Troelsen and Japikse, 2022)
        {
            foreach (var pair in dictionary)
            {
                foreach (var keyword in pair.Key)
                {
                    if (lowerInput.Contains(keyword.Trim().ToLower()))
                    {
                        return pair.Value[rand.Next(pair.Value.Length)];
                    }
                }
            }
            return null;
        }
    }
}

// Microsoft, n.d. Dictionary<TKey,TValue> class. Available at: https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 [Accessed 27 March 2026].
// GeeksforGeeks, 2023. C# String Contains() Method. Available at: https://www.geeksforgeeks.org/c-sharp-string-contains-method/ [Accessed 27 March 2026].
// Troelsen, A. and Japikse, P., 2022. Pro C# 10 with .Net 6: Foundational Principles and Practices in Programming. 11th ed. New York: Apress.