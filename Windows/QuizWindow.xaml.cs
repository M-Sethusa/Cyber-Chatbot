using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ST10276263_CyberChatbot_P2
{
    // Window for the cybersecurity quiz
    public partial class QuizWindow : Window
    {
        // Tracks the current question and score
        private int quizIndex = 0;
        private int quizScore = 0;

        // True only when user has answered the current question
        private bool awaitingNext = false;

        // The final score, shows only when the window is closed
        public int FinalScore { get; private set; }

        // Total number of questions
        public int TotalQuestions
        {
            get { return QuizManager.GetTotalQuestions(); }
        }

        public QuizWindow()
        {
            InitializeComponent();
            QuizManager.StartNewQuiz();
            ShowQuestion();
        }

        // Shows the current question and builds the answer button for each option
        private void ShowQuestion()
        {
            QuizQuestion question = QuizManager.GetQuestion(quizIndex);

            ProgressText.Text = $"Question {quizIndex + 1} of {QuizManager.GetTotalQuestions()}";
            QuestionText.Text = question.QuestionText;

            OptionsPanel.Children.Clear();
            OptionsPanel.Visibility = Visibility.Visible;
            FeedbackPanel.Visibility = Visibility.Collapsed;
            ActionButton.Visibility = Visibility.Collapsed;

            // True/False questions have no Options array
            string[] answerValues;
            if (question.Options != null)
            {
                answerValues = new[] { "A", "B", "C", "D" };
            }
            else
            {
                answerValues = new[] { "True", "False" };
            }

            for (int i = 0; i < answerValues.Length; i++)
            {
                string label = question.Options != null ? question.Options[i] : answerValues[i];

                Button optionButton = new Button
                {
                    Content = label,
                    Tag = answerValues[i],
                    FontFamily = new FontFamily("Courier New"),
                    FontSize = 13,
                    Padding = new Thickness(10, 8, 10, 8),
                    Margin = new Thickness(0, 0, 0, 6)
                };
                optionButton.Click += OptionButton_Click;
                OptionsPanel.Children.Add(optionButton);
            }

            awaitingNext = false;
        }

        // Checks the chosen answer and shows feedback
        private void OptionButton_Click(object sender, RoutedEventArgs e)
        {
            Button clicked = sender as Button;
            string chosenAnswer = clicked.Tag.ToString();

            QuizQuestion question = QuizManager.GetQuestion(quizIndex);
            bool isCorrect = QuizManager.CheckAnswer(quizIndex, chosenAnswer);

            if (isCorrect)
            {
                quizScore++;
                FeedbackText.Text = $"Correct! {question.Explanation}";
                FeedbackText.Foreground = new SolidColorBrush(Color.FromRgb(0, 120, 0));
            }
            else
            {
                FeedbackText.Text = $"Not quite. {question.Explanation}";
                FeedbackText.Foreground = new SolidColorBrush(Color.FromRgb(200, 50, 50));
            }

            OptionsPanel.Visibility = Visibility.Collapsed;
            FeedbackPanel.Visibility = Visibility.Visible;
            ActionButton.Visibility = Visibility.Visible;

            // Changes button text on the last question
            bool isLastQuestion = quizIndex == QuizManager.GetTotalQuestions() - 1;

            if (isLastQuestion)
            {
                ActionButton.Content = "Finish Quiz";
            }
            else
            {
                ActionButton.Content = "Next Question";
            }
            awaitingNext = true;
        }
        // Moves to the next question, or closes the window when done
        private void ActionButton_Click(object sender, RoutedEventArgs e)
        {
            if (!awaitingNext) return;

            quizIndex++;

            if (quizIndex < QuizManager.GetTotalQuestions())
            {
                ShowQuestion();
            }
            else
            {
                FinalScore = quizScore;
                ActivityLogManager.Log($"Completed quiz — scored {quizScore} out of {QuizManager.GetTotalQuestions()}");
                Close();
            }
        }
    }
}

/* Microsoft, n.d. Color.FromRgb Method. [online] Available at: <https://learn.microsoft.com/en-us/dotnet/api/system.windows.media.color.fromrgb> [Accessed 9 May 2026].
   Microsoft, n.d. SolidColorBrush Class. [online] Available at: <https://learn.microsoft.com/en-us/dotnet/api/system.windows.media.solidcolorbrush> [Accessed 9 May 2026]. */