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
    public partial class DeleteCodePopup : Window
    {
        public DeleteCodePopup()
        {
            InitializeComponent();
        }

        private async void OnDeleteClicked(object? sender, RoutedEventArgs e)
        {
            try
            {
                var codeToDelete = CodeInput.Text?.Trim();

                if (string.IsNullOrWhiteSpace(codeToDelete))
                {
                    await SimpleMessageBox.Show(this, "Please enter a valid keyword.");
                    return;
                }

                string filePath = Path.Combine(Directory.GetCurrentDirectory(), "KeyCode.json");
                List<string> keywords = new();

                if (File.Exists(filePath))
                {
                    try
                    {
                        var existingJson = await File.ReadAllTextAsync(filePath);
                        keywords = JsonSerializer.Deserialize<List<string>>(existingJson) ?? new List<string>();
                    }
                    catch (Exception readEx)
                    {
                        await SimpleMessageBox.Show(this, $"Failed to read KeyCode.json: {readEx.Message}");
                        return;
                    }
                }
                else
                {
                    await SimpleMessageBox.Show(this, "KeyCode.json file not found.");
                    return;
                }

                var match = keywords.FirstOrDefault(k => k.Equals(codeToDelete, StringComparison.OrdinalIgnoreCase));
                if (match == null)
                {
                    await SimpleMessageBox.Show(this, "Keyword not found.");
                    return;
                }

                keywords.Remove(match);

                try
                {
                    var updatedJson = JsonSerializer.Serialize(keywords, new JsonSerializerOptions { WriteIndented = true });
                    await File.WriteAllTextAsync(filePath, updatedJson);
                    await SimpleMessageBox.Show(this, "Keyword deleted successfully.");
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
