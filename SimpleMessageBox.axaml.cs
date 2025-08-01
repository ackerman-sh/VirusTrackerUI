using Avalonia.Controls;
using Avalonia.Interactivity;
using System.Threading.Tasks;

namespace VirusTrackerUI
{
    public partial class SimpleMessageBox : Window
    {
        public SimpleMessageBox(string message)
        {
            InitializeComponent();
            MessageText.Text = message;
        }

        private void Ok_Click(object? sender, RoutedEventArgs e)
        {
            Close();
        }

        public static async Task Show(Window owner, string message)
        {
            var msgBox = new SimpleMessageBox(message);
            await msgBox.ShowDialog(owner);
        }
    }
}
