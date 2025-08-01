using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace VirusTrackerUI
{
    public partial class ScanFolderPopup : Window
    {
        private string? selectedFolderPath;
        private string[] selectedFiles = Array.Empty<string>();

        public ScanFolderPopup()
        {
            InitializeComponent();
            Task.Run(() => ScanManager.LoadKeywordsAsync()).Wait();

            ChooseFolderButton.Click += ChooseFolder_Click;
            ScanButton.Click += Scan_Click;
            ExitButton.Click += (_, _) => this.Close();
        }

        private async void ChooseFolder_Click(object? sender, RoutedEventArgs e)
        {
            try
            {
                var folders = await this.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions());

                if (folders?.Count > 0)
                {
                    selectedFolderPath = folders[0].Path.AbsolutePath;

                    try
                    {
                        selectedFiles = Directory.GetFiles(selectedFolderPath);
                    }
                    catch (Exception ex)
                    {
                        await SimpleMessageBox.Show(this, $"Error reading files: {ex.Message}");
                        return;
                    }

                    FileListPanel.Children.Clear();

                    if (selectedFiles.Length == 0)
                    {
                        FileListPanel.Children.Add(new TextBlock
                        {
                            Text = "No files found in selected folder.",
                            Foreground = Avalonia.Media.Brushes.White
                        });
                    }
                    else
                    {
                        foreach (var file in selectedFiles)
                        {
                            FileListPanel.Children.Add(new TextBlock
                            {
                                Text = Path.GetFileName(file),
                                Foreground = Avalonia.Media.Brushes.White
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                await SimpleMessageBox.Show(this, $"Unexpected error: {ex.Message}");
            }
        }

        private async void Scan_Click(object? sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(selectedFolderPath) || !Directory.Exists(selectedFolderPath))
                {
                    await SimpleMessageBox.Show(this, "Please select a valid folder before scanning.");
                    return;
                }

                if (selectedFiles.Length == 0)
                {
                    await SimpleMessageBox.Show(this, "No files to scan.");
                    return;
                }

                ScanButton.IsEnabled = false;
                ScanProgressBar.Value = 0;
                ScanPercentText.Text = "0%";
                FileListPanel.Children.Clear();

                for (int i = 0; i < selectedFiles.Length; i++)
                {
                    string filePath = selectedFiles[i];
                    string fileName = Path.GetFileName(filePath);
                    string status;

                    try
                    {
                        status = await ScanManager.ScanFileAsync(filePath);
                    }
                    catch (Exception ex)
                    {
                        status = $"Error: {ex.Message}";
                    }

                    FileListPanel.Children.Add(new TextBlock
                    {
                        Text = $"{fileName} - {status}",
                        Foreground = Avalonia.Media.Brushes.White
                    });

                    double percent = ((i + 1) / (double)selectedFiles.Length) * 100;
                    ScanProgressBar.Value = percent;
                    ScanPercentText.Text = $"{Math.Round(percent)}%";
                }

                await SimpleMessageBox.Show(this, "All files have been scanned and added to Valut.");
            }
            catch (Exception ex)
            {
                await SimpleMessageBox.Show(this, $"Scan error: {ex.Message}");
            }
            finally
            {
                ScanButton.IsEnabled = true;
            }
        }
    }
}
