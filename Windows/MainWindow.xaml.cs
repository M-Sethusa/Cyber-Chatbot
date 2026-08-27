using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace ST10276263_CyberChatbot_P2
{
    // Main window that runs the chat
    public partial class MainWindow : Window
    {
        // Delegate for getting a response from user input
        private delegate string ResponseHandler(string input);      // (Microsoft, n.d.)

        // Delegate for displaying a message in the chat window
        private delegate void MessageDisplayHandler(string sender, string message, Color colour);       // (Microsoft, n.d.)

        // Consistent colours used throughout the chat display
        private static readonly Color BotColour = Color.FromRgb(26, 96, 153);       // Dark blue for all bot messages       // (Microsoft, n.d.)
        private static readonly Color UserColour = Color.FromRgb(0, 120, 0);        // Dark green for all user messages     // (Microsoft, n.d.)
        private static readonly Color ErrorColour = Color.FromRgb(200, 50, 50);     // Red for all error messages       // (Microsoft, n.d.)

        // Store user name
        private string userName = "";

        // True while waiting for the user to enter their name
        private bool awaitingName = true;

        // Stores the last topic discussed
        private string lastTopic = "";

        // Tracks the current step of adding a task
        private string taskState = "";
        private string pendingTitle = "";
        private string pendingDescription = "";

        // Checks for due task reminders
        private DispatcherTimer reminderTimer;

        // Delays closing the app so the closing sound can finish
        private DispatcherTimer closeTimer;

        public MainWindow()
        {
            InitializeComponent();

            // Ask for the user's name to begin
            AppendMessage("Bot", "Welcome to the Cybersecurity Awareness Bot!\nPlease enter your name to get started.", BotColour);

            // Starts the reminder timer
            reminderTimer = new DispatcherTimer();
            reminderTimer.Interval = TimeSpan.FromSeconds(10);
            reminderTimer.Tick += ReminderTimer_Tick;
            reminderTimer.Start();
        }

        // Runs after the window loads
        private void Window_Loaded(object sender, RoutedEventArgs e)        // (Troelsen and Japikse, 2022)
        {
            // Play greeting audio after window is displayed
            Audio.PlayGreet();
        }

        // Send Button click
        private void SendButton_Click(object sender, RoutedEventArgs e)     // (Troelsen and Japikse, 2022)
        {
            ProcessInput();
        }

        // Enter key press in input box
        private void UserInputBox_KeyDown(object sender, KeyEventArgs e)        // (Troelsen and Japikse, 2022)
        {
            if (e.Key == Key.Enter)
            {
                ProcessInput();
            }
        }

        // Checks if the input matches any of the given phrases
        private bool MatchesAny(string input, params string[] phrases)
        {
            string lowerInput = input.ToLower();
            foreach (string phrase in phrases)
            {
                if (lowerInput.Contains(phrase))
                {
                    return true;
                }
            }
            return false;
        }

        // Gets the first number found in the input
        private int? ExtractTaskId(string input)
        {
            string digits = "";
            foreach (char c in input)
            {
                if (char.IsDigit(c))
                {
                    digits += c;
                }
                else if (digits.Length > 0)
                {
                    break;
                }
            }

            if (int.TryParse(digits, out int id))
            {
                return id;
            }
            return null;
        }

        private void ProcessInput()     // (Troelsen and Japikse, 2022)
        {
            string input = UserInputBox.Text.Trim();
            UserInputBox.Clear();

            // Play error audio for empty input
            if (string.IsNullOrWhiteSpace(input))
            {
                Audio.ErrorSound();
                if (awaitingName)
                {
                    AppendMessage("Bot", "No name entered. Please type your name to continue.", ErrorColour);
                }
                else
                {
                    AppendMessage("Bot", "I didn't catch that. Please type something!", ErrorColour);
                }
                return;
            }

            // Logic to validate username
            if (awaitingName)
            {
                if (ConversationManager.IsValidName(input))
                {
                    userName = input.Trim();
                    awaitingName = false;

                    AppendMessage("You", input, UserColour);
                    AppendMessage("Bot", ConversationManager.GetGreeting(userName), BotColour);
                    AppendMessage("Bot", "Type 'help' or 'topics' to see what I can assist with.", BotColour);
                    AppendMessage("Bot", "You can also type 'quiz' to test your knowledge, 'add task' to create a reminder, or 'activity log' to see what you've done so far.", BotColour);
                }
                else
                {
                    // Play error audio for invalid name
                    Audio.ErrorSound();
                    AppendMessage("Bot", "Invalid name. Please enter a real name using letters only, at least 2 characters (e.g. 'Matthews').", ErrorColour);
                }
                return;
            }

            // Show what the user typed
            AppendMessage("You", input, UserColour);

            // Handles exiting out of program
            if (input.Equals("exit", StringComparison.OrdinalIgnoreCase))
            {
                AppendMessage("Bot", ConversationManager.GetGoodbye(userName), BotColour);
                Audio.ClosingSound();
                SendButton.IsEnabled = false;
                UserInputBox.IsEnabled = false;

                // Gives the closing sound time to finish before the app shuts down
                closeTimer = new DispatcherTimer();
                closeTimer.Interval = TimeSpan.FromSeconds(4);
                closeTimer.Tick += CloseTimer_Tick;
                closeTimer.Start();

                return;
            }

            // Opens the quiz window
            if (input.Equals("quiz", StringComparison.OrdinalIgnoreCase) || input.Equals("start quiz", StringComparison.OrdinalIgnoreCase)
                || MatchesAny(input, "take a quiz", "test me", "test my knowledge", "play a quiz", "quiz me"))
            {
                OpenQuizWindow();
                return;
            }

            // Continues the task creation conversation
            if (taskState != "")
            {
                HandleTaskInput(input);
                return;
            }

            // Handles natural phrases for creating a task
            if (TryHandleNaturalTaskRequest(input))
            {
                return;
            }

            // Starts the "add task" conversation
            if (input.Equals("add task", StringComparison.OrdinalIgnoreCase) || MatchesAny(input, "add a task", "create a task", "new task"))
            {
                taskState = "awaitingTitle";
                AppendMessage("Bot", "Sure! What would you like to title this task? It should be related to cybersecurity — for example, 'Enable two-factor authentication', 'Update my antivirus software', or 'Change a weak password'.", BotColour);
                return;
            }

            // Displays all stored tasks
            if (input.Equals("view tasks", StringComparison.OrdinalIgnoreCase) || MatchesAny(input, "show tasks", "my tasks", "list tasks", "what are my tasks", "show me my tasks", "pending tasks"))
            {
                DisplayAllTasks();
                return;
            }

            // Marks a task as completed
            if (MatchesAny(input, "complete task", "finish task", "mark task", "task done", "task complete", "i finished task", "i completed task"))
            {
                HandleCompleteTask(input);
                return;
            }

            // Deletes a task
            if (MatchesAny(input, "delete task", "remove task", "cancel task", "get rid of task"))
            {
                HandleDeleteTask(input);
                return;
            }

            // Show conversation history
            if (input.Equals("history", StringComparison.OrdinalIgnoreCase) || MatchesAny(input, "show history", "conversation history", "chat history", "what did we talk about"))
            {
                AppendMessage("Bot", MemoryManager.GetHistory(), BotColour);
                return;
            }

            // Opens the activity log window
            if (input.Equals("activity log", StringComparison.OrdinalIgnoreCase)
                || MatchesAny(input, "show activity", "recent activity", "what have you done", "what did you do", "show me what you did", "what actions have you taken", "summary of actions"))
            {
                OpenActivityLogWindow();
                return;
            }

            // Detects the emotional tone of the input
            string sentimentPrefix = SentimentDetector.Detect(input);

            // Use ConversationFlow to check for follow-up phrases
            if (ConversationFlow.IsFollowUp(input))     // (Troelsen and Japikse, 2022)
            {
                if (!string.IsNullOrEmpty(lastTopic))
                {
                    // Use delegate to get a follow-up response based on last topic
                    ResponseHandler getResponse = ResponseMatcher.GetResponse;
                    string followUpResponse = getResponse(lastTopic);

                    // Use delegate to display the follow-up response
                    MessageDisplayHandler display = AppendMessage;

                    // If last topic still has a match, display it
                    if (followUpResponse != null)
                    {
                        display("Bot", sentimentPrefix + followUpResponse, BotColour);
                    }
                    else
                    {
                        display("Bot", sentimentPrefix + "I don't have more details on that topic. Try asking about something else or type 'topics'.", BotColour);
                    }

                    AppendMessage("Bot", ConversationManager.GetFollowUp(userName), BotColour);
                    return;
                }
                else
                {
                    AppendMessage("Bot", "I'm not sure what topic to expand on. Could you ask a specific question?", BotColour);
                    return;
                }
            }

            // Check for favourite topic
            string memoryResponse = MemoryManager.CheckForFavouriteTopic(input);        // (Troelsen and Japikse, 2022)
            if (memoryResponse == null)
            {
                // Null means invalid topic was entered
                AppendMessage("Bot", "I don't recognise that as a cybersecurity topic. Type 'topics' to see what I can help with.", ErrorColour);
            }
            else if (!string.IsNullOrEmpty(memoryResponse))
            {
                // Valid topic was stored — display confirmation
                AppendMessage("Bot", memoryResponse, BotColour);
            }

            // Use delegate to get bot response from ResponseMatcher
            ResponseHandler responseHandler = ResponseMatcher.GetResponse;      // (Troelsen and Japikse, 2022)
            string response = responseHandler(input);

            // Only store last topic if a valid response was found
            if (response != null)
            {
                lastTopic = input;
                ActivityLogManager.Log($"Asked about: {input}");
            }

            // Use delegate to display messages
            MessageDisplayHandler displayMessage = AppendMessage;

            // If sentiment was detected but no keyword matched, respond to sentiment only
            if (response == null && !string.IsNullOrEmpty(sentimentPrefix))
            {
                displayMessage("Bot", sentimentPrefix + "Feel free to ask me about a specific cybersecurity topic. Type 'topics' to see what I can help with.", BotColour);
            }
            // If no keyword matched and no sentiment detected, play error sound and show default message
            else if (response == null)
            {
                Audio.ErrorSound();
                displayMessage("Bot", "Sorry, I didn't quite understand that.\nCould you rephrase your question?\nType 'topics' to see what I can help with.", ErrorColour);
            }
            // Normal response
            else
            {
                displayMessage("Bot", sentimentPrefix + response, BotColour);
            }

            // Personalised follow-up
            if (!string.IsNullOrWhiteSpace(MemoryManager.FavouriteTopic))
            {
                AppendMessage("Bot", $"As someone interested in {MemoryManager.FavouriteTopic}, you might find this especially useful. {ConversationManager.GetFollowUp(userName)}", BotColour);
            }
            else
            {
                AppendMessage("Bot", ConversationManager.GetFollowUp(userName), BotColour);
            }
        }

        // Closes the application once the closing sound has had time to finish
        private void CloseTimer_Tick(object sender, EventArgs e)
        {
            closeTimer.Stop();
            Application.Current.Shutdown();
        }

        // Opens the quiz window and shows the final score
        private void OpenQuizWindow()
        {
            ActivityLogManager.Log("Started cybersecurity quiz");

            QuizWindow quizWindow = new QuizWindow { Owner = this };
            quizWindow.ShowDialog();

            AppendMessage("Bot", $"Quiz complete! You scored {quizWindow.FinalScore} out of {quizWindow.TotalQuestions}.", BotColour);
        }

        // Opens the activity log window
        private void OpenActivityLogWindow()
        {
            ActivityLogWindow activityLogWindow = new ActivityLogWindow { Owner = this };
            activityLogWindow.ShowDialog();
        }

        // Handles each step of adding a task
        private void HandleTaskInput(string input)
        {
            if (taskState == "awaitingTitle")
            {
                // Stores the title
                pendingTitle = input;
                taskState = "awaitingDescription";
                AppendMessage("Bot", "Got it. Please give a short description for this task.", BotColour);
            }
            else if (taskState == "awaitingDescription")
            {
                // Stores the description
                pendingDescription = input;
                taskState = "awaitingReminder";
                AppendMessage("Bot", "When should I remind you? Please enter a date and time (e.g. '2026-06-25 14:30'), or type 0 for no reminder.", BotColour);
            }
            else if (taskState == "awaitingReminder")
            {
                DateTime? reminderTime = ParseReminderInput(input);

                // Saves the task
                TaskManager.AddTask(pendingTitle, pendingDescription, reminderTime);
                ActivityLogManager.Log($"Added task: '{pendingTitle}'");

                if (reminderTime == null)
                {
                    AppendMessage("Bot", $"Task added: '{pendingTitle}'. No reminder was set.", BotColour);
                }
                else
                {
                    AppendMessage("Bot", $"Task added: '{pendingTitle}'. I'll remind you on {reminderTime.Value:f}.", BotColour);
                }

                // Resets the task state
                taskState = "";
                pendingTitle = "";
                pendingDescription = "";
            }
            else if (taskState == "awaitingReminderYesNo")
            {
                // Handles the yes/no reminder follow-up
                if (input.Trim().ToLower().StartsWith("y"))
                {
                    taskState = "awaitingReminder";
                    AppendMessage("Bot", "When should I remind you? Please enter a date and time (e.g. '2026-06-25 14:30'), or type 0 for no reminder.", BotColour);
                }
                else
                {
                    TaskManager.AddTask(pendingTitle, "", null);
                    ActivityLogManager.Log($"Added task: '{pendingTitle}'");
                    AppendMessage("Bot", $"Task added: '{pendingTitle}'. No reminder was set.", BotColour);
                    taskState = "";
                    pendingTitle = "";
                }
            }
        }

        // Turns the reminder input into a date/time
        // Accepts a date and time (e.g. "2026-06-25 14:30"), or 0 for no reminder
        private DateTime? ParseReminderInput(string input)
        {
            if (string.IsNullOrWhiteSpace(input) || input.Trim() == "0")
                return null;

            if (DateTime.TryParse(input.Trim(), out DateTime reminderTime))
            {
                return reminderTime;
            }

            return null;
        }

        // Recognises natural phrases for creating a task with a reminder
        private bool TryHandleNaturalTaskRequest(string input)
        {
            string lowerInput = input.ToLower();

            // Phrases for setting a reminder
            string[] reminderPhrases = { "remind me to ", "set a reminder to ", "set a reminder for ", "add a reminder to ", "add a reminder for " };
            foreach (string phrase in reminderPhrases)
            {
                if (lowerInput.Contains(phrase))
                {
                    string rawTitle = ExtractTextAfterPhrase(input, phrase);
                    if (string.IsNullOrWhiteSpace(rawTitle)) continue;

                    var (cleanedTitle, reminderTime) = ExtractReminderFromText(rawTitle);
                    pendingDescription = "";

                    if (reminderTime.HasValue)
                    {
                        // Creates the task immediately if a date was found
                        TaskManager.AddTask(cleanedTitle, "", reminderTime);
                        ActivityLogManager.Log($"Added task: '{cleanedTitle}'");
                        AppendMessage("Bot", $"Reminder set for '{cleanedTitle}' on {reminderTime.Value:f}.", BotColour);
                    }
                    else
                    {
                        // Asks for the reminder time if no date was found
                        pendingTitle = cleanedTitle;
                        taskState = "awaitingReminder";
                        AppendMessage("Bot", $"Got it — I'll set up a task titled '{cleanedTitle}'. When should I remind you? Please enter a date and time (e.g. '2026-06-25 14:30'), or type 0 for no reminder.", BotColour);
                    }

                    return true;
                }
            }

            // Phrases for creating a task
            string[] taskPhrases = { "task to ", "task for " };
            foreach (string phrase in taskPhrases)
            {
                if (lowerInput.Contains(phrase))
                {
                    string rawTitle = ExtractTextAfterPhrase(input, phrase);
                    if (string.IsNullOrWhiteSpace(rawTitle)) continue;

                    var (cleanedTitle, reminderTime) = ExtractReminderFromText(rawTitle);
                    pendingDescription = "";

                    if (reminderTime.HasValue)
                    {
                        // Creates the task immediately if a date was found
                        TaskManager.AddTask(cleanedTitle, "", reminderTime);
                        ActivityLogManager.Log($"Added task: '{cleanedTitle}'");
                        AppendMessage("Bot", $"Task added: '{cleanedTitle}'. I'll remind you on {reminderTime.Value:f}.", BotColour);
                    }
                    else
                    {
                        // Asks if a reminder is wanted
                        pendingTitle = cleanedTitle;
                        taskState = "awaitingReminderYesNo";
                        AppendMessage("Bot", $"Got it — I'll create a task titled '{cleanedTitle}'. Would you like to set a reminder for it? (yes/no)", BotColour);
                    }

                    return true;
                }
            }

            return false;
        }

        // Gets the text after a trigger phrase
        private string ExtractTextAfterPhrase(string input, string phrase)
        {
            int index = input.ToLower().IndexOf(phrase);
            if (index < 0) return null;

            string result = input.Substring(index + phrase.Length).Trim();
            result = result.TrimEnd('.', '!', '?').Trim();

            // Capitalise the first letter for a cleaner task title
            if (result.Length > 0)
            {
                result = char.ToUpper(result[0]) + result.Substring(1);
            }

            return result;
        }

        // Finds a date keyword in the text and removes it
        private (string title, DateTime? reminderTime) ExtractReminderFromText(string text)
        {
            string lowerText = text.ToLower();

            if (lowerText.Contains("tomorrow"))
            {
                return (RemoveWord(text, "tomorrow"), DateTime.Now.AddDays(1));
            }

            if (lowerText.Contains("next week"))
            {
                return (RemoveWord(text, "next week"), DateTime.Now.AddDays(7));
            }

            if (lowerText.Contains("today"))
            {
                return (RemoveWord(text, "today"), DateTime.Now.AddHours(1));
            }

            // No recognised date keyword found
            return (text, null);
        }

        // Removes a word from the text
        private string RemoveWord(string text, string word)
        {
            int index = text.ToLower().IndexOf(word);
            if (index < 0) return text.Trim();

            string result = text.Remove(index, word.Length);
            result = result.Trim().TrimEnd('.', '!', '?');
            return result.Trim();
        }

        // Shows all stored tasks
        private void DisplayAllTasks()
        {
            var tasks = TaskManager.GetAllTasks();

            if (tasks.Count == 0)
            {
                AppendMessage("Bot", "You don't have any tasks yet. Type 'add task' to create one!", BotColour);
                return;
            }

            string taskList = "Here are your current tasks:\n\n";
            foreach (var task in tasks)
            {
                string status = task.IsCompleted ? "[Completed]" : "[Pending]";
                string reminderText = task.ReminderTime.HasValue ? $"Reminder: {task.ReminderTime.Value:f}" : "No reminder set";
                taskList += $"{task.Id}. {status} {task.Title}\n   {task.Description}\n   {reminderText}\n\n";
            }

            AppendMessage("Bot", taskList.Trim(), BotColour);
        }

        // Marks a task as complete by its Id
        private void HandleCompleteTask(string input)
        {
            int? id = ExtractTaskId(input);

            if (id.HasValue)
            {
                bool success = TaskManager.MarkComplete(id.Value);
                if (success)
                {
                    AppendMessage("Bot", $"Task {id} marked as completed. Well done!", BotColour);
                    ActivityLogManager.Log($"Completed task {id}");
                }
                else
                {
                    AppendMessage("Bot", $"I couldn't find a task with Id {id}. Type 'view tasks' to see your task list.", ErrorColour);
                }
            }
            else
            {
                AppendMessage("Bot", "Please specify a task Id, e.g. 'complete task 1'.", ErrorColour);
            }
        }

        // Deletes a task by its Id
        private void HandleDeleteTask(string input)
        {
            int? id = ExtractTaskId(input);

            if (id.HasValue)
            {
                bool success = TaskManager.DeleteTask(id.Value);
                if (success)
                {
                    AppendMessage("Bot", $"Task {id} has been deleted.", BotColour);
                    ActivityLogManager.Log($"Deleted task {id}");
                }
                else
                {
                    AppendMessage("Bot", $"I couldn't find a task with Id {id}. Type 'view tasks' to see your task list.", ErrorColour);
                }
            }
            else
            {
                AppendMessage("Bot", "Please specify a task Id, e.g. 'delete task 1'.", ErrorColour);
            }
        }

        // Shows a pop-up for any due reminders
        private void ReminderTimer_Tick(object sender, EventArgs e)     // (Troelsen and Japikse, 2022)
        {
            var tasks = TaskManager.GetAllTasks();

            foreach (var task in tasks)
            {
                if (task.ReminderTime.HasValue && !task.ReminderNotified && !task.IsCompleted && task.ReminderTime.Value <= DateTime.Now)
                {
                    Audio.AlertSound();
                    MessageBox.Show(
                        $"Reminder: {task.Title}\n\n{task.Description}",
                        "Task Reminder",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    TaskManager.MarkReminderNotified(task.Id);
                }
            }
        }

        // Shows the chat panel
        private void NavChatButton_Click(object sender, RoutedEventArgs e)      // (Troelsen and Japikse, 2022)
        {
            ChatPanelBorder.Visibility = Visibility.Visible;
            InputAreaBorder.Visibility = Visibility.Visible;
            UserInputBox.Focus();

            NavChatButton.Background = new SolidColorBrush(Color.FromRgb(46, 134, 193));
        }

        // Opens the task assistant window
        private void NavTasksButton_Click(object sender, RoutedEventArgs e)     // (Troelsen and Japikse, 2022)
        {
            TaskWindow taskWindow = new TaskWindow { Owner = this };
            taskWindow.ShowDialog();
        }

        // Opens the quiz window
        private void NavQuizButton_Click(object sender, RoutedEventArgs e)
        {
            OpenQuizWindow();
        }

        // Opens the activity log window
        private void NavActivityLogButton_Click(object sender, RoutedEventArgs e)
        {
            OpenActivityLogWindow();
        }

        // Adds a message to the chat
        private void AppendMessage(string sender, string message, Color colour)     // (Troelsen and Japikse, 2022)
        {
            // Records every message into the conversation history
            MemoryManager.AddToHistory(sender, message);

            // Light bubble background, aligned to alternate sides for each sender
            SolidColorBrush bubbleBackground;
            HorizontalAlignment bubbleAlignment;
            if (sender == "You")
            {
                bubbleBackground = new SolidColorBrush(Color.FromRgb(217, 242, 217));
                bubbleAlignment = HorizontalAlignment.Right;
            }
            else
            {
                bubbleBackground = new SolidColorBrush(Color.FromRgb(214, 233, 248));
                bubbleAlignment = HorizontalAlignment.Left;
            }

            // Red-tinted bubble for error messages, overriding the usual bot bubble colour
            if (colour == ErrorColour)
            {
                bubbleBackground = new SolidColorBrush(Color.FromRgb(248, 214, 214));
            }

            TextBlock messageText = new TextBlock
            {
                TextWrapping = TextWrapping.Wrap,
                FontFamily = new FontFamily("Courier New")
            };

            // Sender label
            Run senderRun = new Run($"[{sender}]: ")
            {
                Foreground = new SolidColorBrush(colour),
                FontWeight = FontWeights.Bold
            };

            // Message text — black to match the white Mac background
            Run messageRun = new Run(message)
            {
                Foreground = new SolidColorBrush(Colors.Black)      // (Microsoft, n.d.)
            };

            messageText.Inlines.Add(senderRun);
            messageText.Inlines.Add(messageRun);

            // Rounded bubble container around the message
            Border bubble = new Border
            {
                Background = bubbleBackground,
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(10),
                Margin = new Thickness(0, 4, 0, 4),
                MaxWidth = 500,
                HorizontalAlignment = bubbleAlignment,
                Child = messageText
            };

            BlockUIContainer container = new BlockUIContainer(bubble);
            ChatDisplay.Document.Blocks.Add(container);

            // Auto-scroll to the latest message
            ChatDisplay.ScrollToEnd();
        }
    }
}

/* Microsoft, n.d. Color.FromRgb Method. [online] Available at: <https://learn.microsoft.com/en-us/dotnet/api/system.windows.media.color.fromrgb> [Accessed 9 May 2026].
   Microsoft, n.d. Delegates (C# Programming Guide). [online] Available at: <https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/delegates/> [Accessed 10 May 2026].
   Microsoft, n.d. SolidColorBrush Class. [online] Available at: <https://learn.microsoft.com/en-us/dotnet/api/system.windows.media.solidcolorbrush> [Accessed 9 May 2026].
   Microsoft, n.d. StringComparison Enum. [online] Available at: <https://learn.microsoft.com/en-us/dotnet/api/system.stringcomparison> [Accessed  9 May 2026].
   Troelsen, A. and Japikse, P., 2022. Pro C# 10 with .Net 6: Foundational Principles and Practices in Programming. 11th ed. New York: Apress. */