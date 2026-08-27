using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace ST10276263_CyberChatbot_P2
{
    internal class TaskManager
    {
        // Connection string for the CyberChatbotDB SQL Server LocalDB database
        private static string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=CyberChatbotDB;Integrated Security=True";

        // Method adds a new task with title, description, and optional reminder
        public static void AddTask(string title, string description, DateTime? reminderTime)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO Tasks (Title, Description, ReminderTime, ReminderNotified, IsCompleted) VALUES (@Title, @Description, @ReminderTime, 0, 0)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Title", title);
                    cmd.Parameters.AddWithValue("@Description", description ?? "");
                    cmd.Parameters.AddWithValue("@ReminderTime", (object)reminderTime ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Method returns the full list of tasks currently stored
        public static List<TaskItem> GetAllTasks()      // (Troelsen and Japikse, 2022)
        {
            List<TaskItem> tasks = new List<TaskItem>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT Id, Title, Description, ReminderTime, ReminderNotified, IsCompleted FROM Tasks";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            TaskItem task = new TaskItem
                            {
                                Id = reader.GetInt32(0),
                                Title = reader.GetString(1),
                                Description = reader.IsDBNull(2) ? "" : reader.GetString(2),
                                ReminderTime = reader.IsDBNull(3) ? (DateTime?)null : reader.GetDateTime(3),
                                ReminderNotified = reader.GetBoolean(4),
                                IsCompleted = reader.GetBoolean(5)
                            };
                            tasks.Add(task);
                        }
                    }
                }
            }

            return tasks;
        }

        // Method marks a task as completed using its Id
        public static bool MarkComplete(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE Tasks SET IsCompleted = 1 WHERE Id = @Id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    // Return false if no task with the given id exists
                    int rows = cmd.ExecuteNonQuery();
                    return rows > 0;
                }
            }
        }

        // Method deletes a task using its Id
        public static bool DeleteTask(int id)       // (Troelsen and Japikse, 2022)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Tasks WHERE Id = @Id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    // RemoveAll returns the number of items removed, when its greater than 0, it is deleted
                    int rows = cmd.ExecuteNonQuery();
                    return rows > 0;
                }
            }
        }

        // Marks the task's reminder as already notified
        public static void MarkReminderNotified(int id)     // (Troelsen and Japikse, 2022)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE Tasks SET ReminderNotified = 1 WHERE Id = @Id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}

// Troelsen, A. and Japikse, P., 2022. Pro C# 10 with .Net 6: Foundational Principles and Practices in Programming. 11th ed. New York: Apress.