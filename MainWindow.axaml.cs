using Avalonia.Controls;
using Avalonia.Interactivity;
using System;


namespace VirusTrackerUI
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Hook up menu events
            ScanSingleFileMenu.Click += ScanSingleFile_Click;
            ScanSingleFolderMenu.Click += ScanSingleFolder_Click;
            ExitMenu.Click += Exit_Click;

            AddCodeMenu.Click += AddCode_Click;
            DeleteCodeMenu.Click += DeleteCode_Click;
            VaultMenu.Click += Vault_Click;
            AboutMenu.Click += About_Click;
        }

        private void ScanSingleFile_Click(object? sender, RoutedEventArgs e)
        {
            var popup = new ScanFilePopup();
            popup.ShowDialog(this); 
        }

        private void ScanSingleFolder_Click(object? sender, RoutedEventArgs e)
        {
            var popup = new ScanFolderPopup();
            popup.ShowDialog(this); 
        }

        private  void Exit_Click(object? sender, RoutedEventArgs e)
        {
            Close();
        }

        private void AddCode_Click(object? sender, RoutedEventArgs e)
        {
            var popup = new AddCodePopup();
            popup.ShowDialog(this); 
        }

        private void DeleteCode_Click(object? sender, RoutedEventArgs e)
        {
            var popup = new DeleteCodePopup();
            popup.ShowDialog(this); 
        }

        private void Vault_Click(object? sender, RoutedEventArgs e)
        {
            var popup = new ValutPopup();
            popup.ShowDialog(this); 
        }
        private void About_Click(object? sender, RoutedEventArgs e)
        {
            var popup = new AboutPopup();
            popup.ShowDialog(this); 
        }
    }
}
