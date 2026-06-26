using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace CyberSecurityChatBot
{
    public class user_name
    {
        private readonly string filename = "user_names.txt";

        public string submit_name(TextBox txtUserName, ListView chats)
        {
            // Create file if it doesn't exist
            if (!File.Exists(filename))
            {
                File.Create(filename).Close();
            }

            string name = txtUserName.Text.Trim();

            // Validate username
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter your name.",
                    "Cybersecurity Chatbot",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return "";
            }

            bool exists = check_name(name);

            if (!exists)
            {
                File.AppendAllText(filename, name + Environment.NewLine);

                error_method(
                    "ChatBot",
                    $"Hello {name}! Welcome to the Cybersecurity Awareness Chatbot.\n\nI'm here to help you stay safe online.",
                    chats);
            }
            else
            {
                error_method(
                    "ChatBot",
                    $"Welcome back {name}! How can I help you today?",
                    chats);
            }

            return name;
        }

        // Check whether the username already exists
        private bool check_name(string name)
        {
            if (!File.Exists(filename))
                return false;

            string[] names = File.ReadAllLines(filename);

            foreach (string item in names)
            {
                if (item.Trim().Equals(name.Trim(),
                    StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        // Display messages in the chat window
        private void error_method(string sender, string message, ListView chats)
        {
            Border border = new Border
            {
                Margin = new Thickness(5),
                Padding = new Thickness(8),
                CornerRadius = new CornerRadius(8),
                BorderThickness = new Thickness(1)
            };

            if (sender.ToLower().Contains("chatbot"))
            {
                border.Background = Brushes.LightBlue;
                border.BorderBrush = Brushes.SteelBlue;
            }
            else
            {
                border.Background = Brushes.LightGray;
                border.BorderBrush = Brushes.Gray;
            }

            TextBlock text = new TextBlock
            {
                TextWrapping = TextWrapping.Wrap
            };

            text.Inlines.Add(new Run
            {
                Text = sender + ": ",
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.DarkBlue
            });

            text.Inlines.Add(new Run
            {
                Text = message,
                Foreground = Brushes.Black
            });

            border.Child = text;

            chats.Items.Add(border);

            // Automatically scroll to the latest message
            chats.ScrollIntoView(chats.Items[chats.Items.Count - 1]);
        }
    }
}