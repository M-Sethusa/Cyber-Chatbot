# WPF GUI Application for Cybersecurity Awareness Bot

## Purpose of the Program

The application serves as an interactive cybersecurity awareness bot that educates users about cybersecurity threats and best practices to avoid becoming a victim of a cyber attack. Part 3 expands on the previous version by introducing a cyberpunk-themed UI, separate popup windows for the Quiz, Task Assistant, and Activity Log, a SQL Server database for task persistence, a 30-question randomised quiz, and a custom-styled reminder popup — making the chatbot more visually engaging, feature-rich, and user-friendly than ever before.

---

## Features

* **Cyberpunk UI Theme** — A fully restyled interface featuring dark backgrounds, neon cyan and magenta accents, glowing borders, and a magenta ASCII art logo across all windows for a consistent visual identity.
* **Chat Bubbles** — Chat messages are displayed in rounded, colour-coded bubbles aligned to alternate sides of the screen — blue for the bot, green for the user, and red for error messages.
* **Popup Windows** — The Quiz, Task Assistant, Activity Log, and Reminder popup are each self-contained windows that open on top of the main chat, keeping the chat interface clean and uncluttered.
* **Task Assistant Window** — A dedicated popup for viewing, adding, completing, and deleting cybersecurity tasks, featuring a date picker and time input for precise reminder scheduling.
* **SQL Server Database** — Tasks are now stored in a SQL Server LocalDB database (`CyberChatbotDB`), meaning tasks persist between sessions even after the application is closed and reopened.
* **Custom Reminder Popup** — When a task reminder fires, a themed popup matching the cyberpunk aesthetic appears instead of the default Windows dialog, complete with a neon alert header and styled OK button.
* **Alert Sound** — An alert sound plays automatically when a task reminder popup appears.
* **30-Question Randomised Quiz** — The cybersecurity quiz now draws 10 questions at random from a pool of 30, covering a wide range of topics including phishing, ransomware, encryption, MFA, social engineering, and more. Each session presents a different set of questions.
* **NLP Task Recognition** — The chatbot recognises natural language phrases for creating tasks and reminders directly from the chat, such as "remind me to update my password" or "add a task to enable two-factor authentication".
* **Activity Log Window** — A dedicated popup displays the 10 most recent actions taken during the session, ordered from oldest to newest.
* **Voice Greeting** — Audio feedback plays automatically when the application launches, along with error and exit sounds.
* **ASCII Art Header** — The "CHATBOT" ASCII art logo is displayed prominently in the header in neon magenta, consistent across all application windows.
* **Keyword Recognition** — The chatbot recognises a wide range of cybersecurity keywords across topics including phishing, passwords, banking scams, public Wi-Fi, online shopping, and more.
* **Randomised Responses** — Multiple responses are stored per keyword so the chatbot never gives the same reply twice, keeping interactions varied and engaging.
* **Conversation Flow** — The chatbot tracks the last discussed topic and responds naturally to follow-up phrases such as "tell me more", "give me another tip", or "explain more", without restarting the conversation.
* **Memory and Recall** — The chatbot stores the user's favourite cybersecurity topic when they declare it (e.g. "I'm interested in phishing") and refers back to it later to personalise responses.
* **Sentiment Detection** — The chatbot detects emotional tones in user input such as worried, frustrated, curious, confused, or happy, and responds with an empathetic prefix before providing cybersecurity information.
* **Input Validation** — Handles empty inputs and invalid names gracefully with helpful error messages and audio feedback. Names must be at least 2 characters and contain letters only.
* **Delegates** — C# delegates are used to handle response retrieval and message display, satisfying the OOP requirements of the project.
* **Colour-Coded Chat Display** — Bot messages appear in blue bubbles, user messages in green bubbles, and error messages in red bubbles for easy readability.

---

## Project Structure

| File | Description |
|---|---|
| `Windows/MainWindow.xaml` | WPF layout — cyberpunk header, chat display, navigation bar, input area, and footer |
| `Windows/MainWindow.xaml.cs` | Core UI logic, delegate usage, input processing, NLP task handling, and chat bubble display |
| `Windows/TaskWindow.xaml` | WPF layout for the Task Assistant popup window |
| `Windows/TaskWindow.xaml.cs` | Task viewing, adding, completing, and deleting with date/time reminder picker |
| `Windows/QuizWindow.xaml` | WPF layout for the cybersecurity quiz popup window |
| `Windows/QuizWindow.xaml.cs` | Quiz logic — question display, answer checking, score tracking, and feedback |
| `Windows/ActivityLogWindow.xaml` | WPF layout for the recent activity log popup window |
| `Windows/ActivityLogWindow.xaml.cs` | Loads and displays the 10 most recent activity log entries |
| `Windows/ReminderWindow.xaml` | WPF layout for the custom-styled reminder popup |
| `Windows/ReminderWindow.xaml.cs` | Displays the task title and description when a reminder fires |
| `Managers/ConversationManager.cs` | Greetings, farewells, follow-up messages, and name validation |
| `Managers/ConversationFlow.cs` | Detects follow-up phrases to maintain conversation continuity |
| `Managers/MemoryManager.cs` | Stores and recalls the user's favourite cybersecurity topic and conversation history |
| `Managers/SentimentDetector.cs` | Detects emotional tone and returns empathetic response prefixes |
| `Managers/ResponseMatcher.cs` | Keyword dictionary with randomised multi-response arrays |
| `Managers/QuizManager.cs` | Manages the pool of 30 quiz questions and random selection per session |
| `Managers/ActivityLogManager.cs` | Logs and retrieves recent user actions |
| `Managers/TaskManager.cs` | Handles all task database operations using SQL Server LocalDB |
| `Models/TaskItem.cs` | Holds information for a single task |
| `Models/QuizQuestion.cs` | Holds information for a single quiz question |
| `Models/ActivityLogEntry.cs` | Holds information for a single activity log entry |
| `Helpers/Audio.cs` | Audio playback for greeting, error, exit, and alert sounds |

---

## Prerequisites

Before running this application, ensure you have:

* Windows operating system
* .NET 8.0 SDK or higher
* Visual Studio 2022 (or any C# compatible IDE with WPF support)
* SQL Server LocalDB (included with Visual Studio by default)
* The `Microsoft.Data.SqlClient` NuGet package installed
* The following audio files placed in the project output directory:
  * `CyberGreeting.WAV`
  * `ErrorSound.WAV`
  * `PacManSound.WAV`
  * `AlertSound.mp3`

---

## Database Setup

1. Open **SQL Server Object Explorer** in Visual Studio (View → SQL Server Object Explorer).
2. Expand **(localdb)\MSSQLLocalDB → Databases**.
3. Right-click **Databases** and select **Add New Database**. Name it `CyberChatbotDB`.
4. Expand the new database, right-click **Tables**, and select **Add New Table**.
5. Paste the following into the T-SQL panel and click **Update**:

```sql
CREATE TABLE [dbo].[Tasks]
(
    [Id]               INT            IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Title]            NVARCHAR(255)  NOT NULL,
    [Description]      NVARCHAR(1000) NULL,
    [ReminderTime]     DATETIME       NULL,
    [ReminderNotified] BIT            NOT NULL DEFAULT 0,
    [IsCompleted]      BIT            NOT NULL DEFAULT 0
)
```

6. Click **Update Database** in the preview dialog to confirm.

---

## Installation and Setup

1. Clone or download the project from GitHub.
2. Open Visual Studio.
3. Click **File**, then **Open**, then **Project/Solution**.
4. Locate the `.sln` file in the folder where you saved the project and open it.
5. Complete the **Database Setup** steps above.
6. Install the NuGet package by opening **Tools → NuGet Package Manager → Package Manager Console** and running:
   ```
   Install-Package Microsoft.Data.SqlClient
   ```
7. Ensure all audio files (`CyberGreeting.WAV`, `ErrorSound.WAV`, `PacManSound.WAV`, `AlertSound.mp3`) are present in the project folder. In Solution Explorer, select each file, open its **Properties**, and set **Copy to Output Directory** to **Copy if newer**.
8. Once the project is open, press **CTRL + F5** on your keyboard to run the program without debugging.
9. The GUI window will launch automatically.

---

## Usage Guide

1. **Launch the application.** A voice greeting will play automatically as the window opens.
2. **Enter your name** in the input box and press **OK** or **Enter**. Names must contain letters only (no numbers or special characters) and must be at least 2 characters long.
3. **A personalised greeting** will appear in the chat display, along with prompts to type `help`, `topics`, `quiz`, `add task`, or `activity log`.
4. **Type a keyword or question** related to any of the displayed topics, such as `phishing`, `password`, `public wifi`, or `bank sms`, and the chatbot will respond with relevant cybersecurity advice.
5. **Use follow-up phrases** such as `tell me more`, `give me another tip`, or `explain more` to continue on the current topic without starting over.
6. **Declare a favourite topic** by saying something like `I'm interested in phishing` or `I want to learn about passwords`. The chatbot will remember this and personalise follow-up messages accordingly.
7. **Express how you feel** — if you type something like `I'm worried about online scams` or `I'm confused about phishing`, the chatbot will detect your sentiment and respond empathetically before providing advice.
8. **Add a task** by typing `add task` and following the prompts, or use a natural phrase like `remind me to update my antivirus`. You can also click the **Task Assistant** button in the navigation bar to open the dedicated task management window, where you can select a date and time for your reminder using the date picker.
9. **Take the quiz** by typing `quiz` or clicking the **Quiz** button. 10 questions are randomly selected from a pool of 30 each time.
10. **View recent activity** by typing `activity log` or clicking the **Activity Log** button.
11. **View conversation history** by typing `history`.
12. **Type `exit`** to end the chat. A closing sound will play and the application will close after a short delay.

---

## Example Interactions

| User Input | What the Chatbot Does |
|---|---|
| `Matthews` | Validates name, displays personalised greeting |
| `topics` | Displays full list of available cybersecurity topics |
| `I'm worried about phishing` | Detects worried sentiment, responds empathetically, then gives phishing advice |
| `I'm interested in passwords` | Stores favourite topic, confirms with a varied message |
| `tell me more` | Recalls last topic and provides an additional random response |
| `remind me to update my antivirus` | Creates a task and asks for a date and time |
| `add task` | Starts the multi-step task creation conversation |
| `view tasks` | Displays all current tasks from the database |
| `complete task 1` | Marks task 1 as completed |
| `delete task 2` | Deletes task 2 from the database |
| `quiz` | Opens the quiz window with 10 randomly selected questions |
| `activity log` | Opens the recent activity log window |
| `history` | Displays the full conversation history |
| `exit` | Plays closing sound and closes the application |

---

## References

GeeksforGeeks, 2023. Char.IsLetter() Method in C#. [online] Available at: <https://www.geeksforgeeks.org/c-sharp-char-isletter-method/> [Accessed 28 March 2026].
GeeksforGeeks, 2025. C# String Contains() Method. [online] Available at: <https://www.geeksforgeeks.org/c-sharp-string-contains-method/> [Accessed 9 May 2026].
GeeksforGeeks, 2025. C# String ToLower() Method. [online] Available at: <https://www.geeksforgeeks.org/c-sharp-string-tolower-method/> [Accessed 10 May 2026].
Microsoft, n.d. Color.FromRgb Method. [online] Available at: <https://learn.microsoft.com/en-us/dotnet/api/system.windows.media.color.fromrgb> [Accessed 9 May 2026].
Microsoft, n.d. Delegates (C# Programming Guide). [online] Available at: <https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/delegates/> [Accessed 10 May 2026].
Microsoft, n.d. MediaPlayer Class. [online] Available at: <https://learn.microsoft.com/en-us/dotnet/api/system.windows.media.mediaplayer> [Accessed 22 June 2026].
Microsoft, n.d. Microsoft.Data.SqlClient Namespace. [online] Available at: <https://learn.microsoft.com/en-us/dotnet/api/microsoft.data.sqlclient> [Accessed 22 June 2026].
Microsoft, n.d. SolidColorBrush Class. [online] Available at: <https://learn.microsoft.com/en-us/dotnet/api/system.windows.media.solidcolorbrush> [Accessed 9 May 2026].
Microsoft, n.d. SoundPlayer Class. [online] Available at: <https://learn.microsoft.com/en-us/dotnet/api/system.media.soundplayer> [Accessed 26 March 2026].
Microsoft, n.d. String.Contains Method. [online] Available at: <https://learn.microsoft.com/en-us/dotnet/api/system.string.contains> [Accessed 9 May 2026].
Microsoft, n.d. String.Format Method. [online] Available at: <https://learn.microsoft.com/en-us/dotnet/api/system.string.format> [Accessed 13 May 2026].
Microsoft, n.d. String.IndexOf Method. [online] Available at: <https://learn.microsoft.com/en-us/dotnet/api/system.string.indexof> [Accessed 13 May 2026].
Microsoft, n.d. String.IsNullOrWhiteSpace Method. [online] Available at: <https://learn.microsoft.com/en-us/dotnet/api/system.string.isnullorwhitespace> [Accessed 26 March 2026].
Microsoft, n.d. String.Substring Method. [online] Available at: <https://learn.microsoft.com/en-us/dotnet/api/system.string.substring> [Accessed 13 May 2026].
Microsoft, n.d. String.ToLower Method. [online] Available at: <https://learn.microsoft.com/en-us/dotnet/api/system.string.tolower> [Accessed 11 May 2026].
Microsoft, n.d. StringComparison Enum. [online] Available at: <https://learn.microsoft.com/en-us/dotnet/api/system.stringcomparison> [Accessed 9 May 2026].
Troelsen, A. and Japikse, P., 2022. Pro C# 10 with .Net 6: Foundational Principles and Practices in Programming. 11th ed. New York: Apress.
W3Schools, n.d. C# Arrays. [online] Available at: <https://www.w3schools.com/cs/cs_arrays.php> [Accessed 9 May 2026].
