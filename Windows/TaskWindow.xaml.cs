using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ST10276263_CyberChatbot_P2
{
    // Window that manages the user's tasks
    public partial class TaskWindow : Window
    {
        private static readonly Color BotColour = Color.FromRgb(0, 240, 255);

        public TaskWindow()
        {
            InitializeComponent();
            RefreshTasksView();
        }

        // Shows the add-task form
        private void ShowAddFormButton_Click(object sender, RoutedEventArgs e)
        {
            ShowAddFormButton.Visibility = Visibility.Collapsed;
            AddTaskForm.Visibility = Visibility.Visible;
            TitleBox.Focus();
        }

        // Closes the form without saving
        private void CancelAddButton_Click(object sender, RoutedEventArgs e)
        {
            HideAddForm();
        }

        // Saves the new task
        private void SaveTaskButton_Click(object sender, RoutedEventArgs e)
        {
            string title = TitleBox.Text.Trim();
            string description = DescriptionBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Please enter a title for the task.", "Title required", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DateTime? reminderTime = null;

            // Only set a reminder if a date was selected
            if (ReminderDatePicker.SelectedDate != null)
            {
                // A time must also be entered alongside the date
                bool isValidTime = TimeSpan.TryParse(ReminderTimeBox.Text.Trim(), out TimeSpan reminderTimeSpan);
                if (!isValidTime)
                {
                    MessageBox.Show("Please enter a valid time (e.g. 14:30).", "Invalid time", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                reminderTime = ReminderDatePicker.SelectedDate.Value.Date.Add(reminderTimeSpan);
            }

            TaskManager.AddTask(title, description, reminderTime);
            ActivityLogManager.Log($"Added task: '{title}'");

            HideAddForm();
            RefreshTasksView();
        }

        // Clears and hides the form
        private void HideAddForm()
        {
            TitleBox.Clear();
            DescriptionBox.Clear();
            ReminderDatePicker.SelectedDate = null;
            ReminderTimeBox.Clear();
            AddTaskForm.Visibility = Visibility.Collapsed;
            ShowAddFormButton.Visibility = Visibility.Visible;
        }

        // Shows the task list
        private void RefreshTasksView()
        {
            TasksListPanel.Children.Clear();

            var tasks = TaskManager.GetAllTasks();

            if (tasks.Count == 0)
            {
                TextBlock emptyMessage = new TextBlock
                {
                    Text = "You don't have any tasks yet. Click '+ Add New Task' to create one!",
                    FontFamily = new FontFamily("Courier New"),
                    FontSize = 14,
                    Foreground = new SolidColorBrush(Color.FromRgb(224, 255, 255)),
                    Margin = new Thickness(0, 10, 0, 0)
                };
                TasksListPanel.Children.Add(emptyMessage);
                return;
            }

            foreach (var task in tasks)
            {
                TasksListPanel.Children.Add(BuildTaskCard(task));
            }
        }

        // Builds one task card
        private Border BuildTaskCard(TaskItem task)
        {
            Border taskCard = new Border
            {
                BorderThickness = new Thickness(2),
                Margin = new Thickness(0, 0, 0, 10),
                Padding = new Thickness(10)
            };

            // Dark green tint with a green border if completed, dark panel with a cyan border otherwise
            if (task.IsCompleted)
            {
                taskCard.Background = new SolidColorBrush(Color.FromRgb(10, 40, 20));
                taskCard.BorderBrush = new SolidColorBrush(Color.FromRgb(57, 255, 20));
            }
            else
            {
                taskCard.Background = new SolidColorBrush(Color.FromRgb(13, 17, 23));
                taskCard.BorderBrush = new SolidColorBrush(Color.FromRgb(0, 240, 255));
            }

            StackPanel content = new StackPanel();

            // Shows the task's status
            string status;
            if (task.IsCompleted)
            {
                status = "[Completed] ";
            }
            else
            {
                status = "[Pending] ";
            }

            // Shows the task Id, status, and title
            TextBlock titleText = new TextBlock
            {
                Text = $"{task.Id}. {status}{task.Title}",
                FontFamily = new FontFamily("Courier New"),
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(BotColour)
            };

            // Shows the task description
            TextBlock descriptionText = new TextBlock
            {
                Text = task.Description,
                FontFamily = new FontFamily("Courier New"),
                FontSize = 13,
                Foreground = new SolidColorBrush(Color.FromRgb(224, 255, 255)),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 4, 0, 0)
            };

            // Shows the reminder time, or says there isn't one
            string reminderInfo;
            if (task.ReminderTime.HasValue)
            {
                reminderInfo = $"Reminder: {task.ReminderTime.Value:f}";
            }
            else
            {
                reminderInfo = "No reminder set";
            }

            TextBlock reminderText = new TextBlock
            {
                Text = reminderInfo,
                FontFamily = new FontFamily("Courier New"),
                FontSize = 12,
                Foreground = new SolidColorBrush(Color.FromRgb(160, 200, 210)),
                Margin = new Thickness(0, 4, 0, 8)
            };

            // Holds the action buttons
            StackPanel buttonsPanel = new StackPanel { Orientation = Orientation.Horizontal };

            // Only shows "Mark Complete" if the task isn't already completed
            if (!task.IsCompleted)
            {
                Button completeButton = new Button
                {
                    Content = "Mark Complete",
                    Padding = new Thickness(10, 4, 10, 4),
                    Margin = new Thickness(0, 0, 8, 0),
                    Tag = task.Id,
                    Background = new SolidColorBrush(Color.FromRgb(13, 17, 23)),
                    Foreground = new SolidColorBrush(Color.FromRgb(0, 240, 255)),
                    BorderBrush = new SolidColorBrush(Color.FromRgb(0, 240, 255))
                };
                completeButton.Click += CompleteTaskButton_Click;
                buttonsPanel.Children.Add(completeButton);
            }

            Button deleteButton = new Button
            {
                Content = "Delete",
                Padding = new Thickness(10, 4, 10, 4),
                Tag = task.Id,
                Background = new SolidColorBrush(Color.FromRgb(13, 17, 23)),
                Foreground = new SolidColorBrush(Color.FromRgb(255, 43, 214)),
                BorderBrush = new SolidColorBrush(Color.FromRgb(255, 43, 214))
            };
            deleteButton.Click += DeleteTaskButton_Click;
            buttonsPanel.Children.Add(deleteButton);

            // Adds everything to the card
            content.Children.Add(titleText);
            content.Children.Add(descriptionText);
            content.Children.Add(reminderText);
            content.Children.Add(buttonsPanel);

            taskCard.Child = content;
            return taskCard;
        }

        // Marks the task as complete
        private void CompleteTaskButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            int id = (int)button.Tag;
            TaskManager.MarkComplete(id);
            ActivityLogManager.Log($"Completed task {id}");
            RefreshTasksView();
        }

        // Deletes the task
        private void DeleteTaskButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            int id = (int)button.Tag;
            TaskManager.DeleteTask(id);
            ActivityLogManager.Log($"Deleted task {id}");
            RefreshTasksView();
        }

        // Closes the window
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}