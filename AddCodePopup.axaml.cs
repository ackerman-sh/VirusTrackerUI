using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Linq;
using System.Threading.Tasks;

namespace VirusTrackerUI
{
    public partial class AddCodePopup : Window
    {
        public AddCodePopup()
        {
            InitializeComponent();
        }

        private async void OnSaveClicked(object? sender, RoutedEventArgs e)
        {
            try
            {
                var newCode = CodeInput.Text?.Trim();

                if (string.IsNullOrWhiteSpace(newCode))
                {
                    await SimpleMessageBox.Show(this, "Please enter a valid keyword.");
                    return;
                }

                // 🔥 FIXED: Use actual project root instead of output dir
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), "KeyCode.json");
                List<string> keywords = new();

                // Load existing keywords
                if (File.Exists(filePath))
                {
                    try
                    {
                        string existingJson = await File.ReadAllTextAsync(filePath);
                        keywords = JsonSerializer.Deserialize<List<string>>(existingJson) ?? new List<string>();
                    }
                    catch (Exception readEx)
                    {
                        await SimpleMessageBox.Show(this, $"Failed to read KeyCode.json: {readEx.Message}");
                        return;
                    }
                }

                // Case-insensitive duplicate check
                if (keywords.Any(k => k.Equals(newCode, StringComparison.OrdinalIgnoreCase)))
                {
                    await SimpleMessageBox.Show(this, "Keyword already exists.");
                    return;
                }

                keywords.Add(newCode);

                try
                {
                    string updatedJson = JsonSerializer.Serialize(keywords, new JsonSerializerOptions { WriteIndented = true });
                    await File.WriteAllTextAsync(filePath, updatedJson);

                    // Confirm write worked
                    var confirmWrite = await File.ReadAllTextAsync(filePath);
                    if (!confirmWrite.Contains(newCode, StringComparison.OrdinalIgnoreCase))
                    {
                        await SimpleMessageBox.Show(this, "Something went wrong. Keyword was not saved.");
                        return;
                    }

                    await SimpleMessageBox.Show(this, "Keyword added successfully.");
                    this.Close();
                }
                catch (Exception writeEx)
                {
                    await SimpleMessageBox.Show(this, $"Failed to write to KeyCode.json: {writeEx.Message}");
                }
            }
            catch (Exception ex)
            {
                await SimpleMessageBox.Show(this, $"Unexpected error: {ex.Message}");
            }
        }
    }
}
