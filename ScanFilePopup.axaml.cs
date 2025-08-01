using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using System;
using System.IO;
using System.Threading.Tasks;

namespace VirusTrackerUI
{
    public partial class ScanFilePopup : Window
    {
        private string? selectedFilePath = null;

        public ScanFilePopup()
        {
            InitializeComponent();
            Task.Run(() => ScanManager.LoadKeywordsAsync()).Wait();

            ChooseFileButton.Click += ChooseFile_Click;
            ScanButton.Click += Scan_Click;
            ExitButton.Click += (_, _) => this.Close();
        }

        private async void ChooseFile_Click(object? sender, RoutedEventArgs e)
        {
            try
            {
                var options = new FilePickerOpenOptions();
                var filePicker = await this.StorageProvider.OpenFilePickerAsync(options);

                if (filePicker?.Count > 0)
                {
                    selectedFilePath = filePicker[0].Path.AbsolutePath;
                    FilePathText.Text = selectedFilePath;
                }
            }
            catch (Exception ex)
            {
                await SimpleMessageBox.Show(this, $"Error choosing file: {ex.Message}");
            }
        }

        private async void Scan_Click(object? sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(selectedFilePath) || !File.Exists(selectedFilePath))
                {
                    await SimpleMessageBox.Show(this, "Please select a valid file before scanning.");
                    return;
                }

                ScanButton.IsEnabled = false;
                ScanProgressBar.Value = 0;
                ScanPercentText.Text = "0%";

                FileStatusPanel.Children.Clear(); // clear previous entries if any

                string status;

                try
                {
                    status = await ScanManager.ScanFileAsync(selectedFilePath);
                }
                catch (Exception ex)
                {
                    status = $"Error: {ex.Message}";
                }

                ScanProgressBar.Value = 100;
                ScanPercentText.Text = "100%";

                // Display the scanned file and status in the panel
                FileStatusPanel.Children.Add(new TextBlock
                {
                    Text = $"{Path.GetFileName(selectedFilePath)} - {status}",
                    Foreground = Avalonia.Media.Brushes.White
                });

                await SimpleMessageBox.Show(this, "Scan completed and added to Valut.");
            }
            catch (Exception ex)
            {
                await SimpleMessageBox.Show(this, $"Unexpected error: {ex.Message}");
            }
            finally
            {
                ScanButton.IsEnabled = true;
            }
        }
    }
}
