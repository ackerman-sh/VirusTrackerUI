using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Newtonsoft.Json;
using Avalonia.Layout;
using Avalonia.Media;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System;

namespace VirusTrackerUI
{
    public partial class ValutPopup : Window
    {
        public ValutPopup()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }

        private ItemsControl SafePanel => this.FindControl<ItemsControl>("SafeItemsPanel");
        private ItemsControl MalformedPanel => this.FindControl<ItemsControl>("MalformedItemsPanel");

        private async void OnRefreshClicked(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            try
            {
                SafePanel.ItemsSource = null;
                MalformedPanel.ItemsSource = null;

                if (!File.Exists("output.json"))
                    return;

                var json = File.ReadAllText("output.json");
                var items = JsonConvert.DeserializeObject<List<FileEntry>>(json);

                if (items == null || items.Count == 0)
                {
                    await SimpleMessageBox.Show(this, "No datas in Valut");
                    return;
                }

                SafePanel.ItemsSource = items
                    .Where(x => x.Status?.ToLower() == "safe")
                    .Select(x => CreateDisplayBlock(x))
                    .ToList();

                MalformedPanel.ItemsSource = items
                    .Where(x => x.Status?.ToLower() == "malformed")
                    .Select(x => CreateDisplayBlock(x, showEvidence: true))
                    .ToList();
            }
            catch (Exception ex)
            {
                await SimpleMessageBox.Show(this, $"Error during refresh: {ex.Message}");
            }
        }

        private async void OnClearClicked(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            try
            {
                File.WriteAllText("output.json", "[]");
                SafePanel.ItemsSource = null;
                MalformedPanel.ItemsSource = null;
                await SimpleMessageBox.Show(this, "All Datas are Deleted Sucessfully");
            }
            catch (Exception ex)
            {
                await SimpleMessageBox.Show(this, $"Error while clearing data: {ex.Message}");
            }
        }

        private StackPanel CreateDisplayBlock(FileEntry entry, bool showEvidence = false)
        {
            try
            {
                var block = new StackPanel
                {
                    Margin = new Thickness(5),
                    Children =
                    {
                        new TextBlock { Text = $"Name: {entry.Name}", Foreground = Brushes.White },
                        new TextBlock { Text = $"Location: {entry.Location}", Foreground = Brushes.Gray }
                    }
                };

                if (showEvidence && entry.Evidence != null && entry.Evidence.Any())
                {
                    block.Children.Add(new TextBlock { Text = $"Evidence: {string.Join(", ", entry.Evidence)}", Foreground = Brushes.Orange });
                }

                block.Children.Add(new TextBlock { Text = "", Height = 5 }); // Spacer

                return block;
            }
            catch
            {
                return new StackPanel(); // In worst case, return an empty block to avoid crashing
            }
        }

        public class FileEntry
        {
            public string Name { get; set; }
            public string Location { get; set; }
            public string Status { get; set; }
            public List<string> Evidence { get; set; }

            public FileEntry()
            {
                Name = string.Empty;
                Location = string.Empty;
                Status = string.Empty;
                Evidence = new List<string>();
            }
        }
    }
}
