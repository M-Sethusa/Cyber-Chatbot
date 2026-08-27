using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ST10276263_CyberChatbot_P2
{
    // Window that shows the user's recent activity log
    public partial class ActivityLogWindow : Window
    {
        public ActivityLogWindow()
        {
            InitializeComponent();
            LoadEntries();
        }

        // Loads the activity log
        private void LoadEntries()      
        {
            ActivityLogListPanel.Children.Clear();

            var entries = ActivityLogManager.GetRecentEntries(10);

            if (entries.Count == 0)
            {
                AddLogLine("No activity has been logged yet.");
                return;
            }

            // Reverse so oldest entries appear at the top and newest at the bottom
            entries.Reverse();

            foreach (var entry in entries)
            {
                AddLogLine($"[{entry.Timestamp:g}]  {entry.Description}");
            }
        }

        // Creates one line of text and adds it to the activity log panel
        private void AddLogLine(string text)        // (MIcrosoft, n.d.)
        {
            TextBlock entryText = new TextBlock
            {
                Text = text,
                FontFamily = new System.Windows.Media.FontFamily("Courier New"),
                FontSize = 13,
                Foreground = new SolidColorBrush(Color.FromRgb(224, 255, 255)),
                TextWrapping = System.Windows.TextWrapping.Wrap,
                Margin = new System.Windows.Thickness(0, 0, 0, 8)
            };
            ActivityLogListPanel.Children.Add(entryText);
        }

        // Closes the activity log window
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}

/* Microsoft, n.d. SolidColorBrush Class. [online] Available at: <https://learn.microsoft.com/en-us/dotnet/api/system.windows.media.solidcolorbrush> [Accessed 9 May 2026]. */