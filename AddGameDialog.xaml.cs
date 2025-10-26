using System.Windows;
using Microsoft.Win32;

namespace GamePortAll
{
    public partial class AddGameDialog : Window
    {
        public string GameName => GameNameTextBox.Text;
        public string GamePath => GamePathTextBox.Text;

        public AddGameDialog()
        {
            InitializeComponent();
            GameNameTextBox.Focus();
        }

        private void Browse_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Title = "Select Game Executable",
                Filter = "Executable Files (*.exe)|*.exe|All Files (*.*)|*.*",
                FilterIndex = 1
            };

            if (openFileDialog.ShowDialog() == true)
            {
                GamePathTextBox.Text = openFileDialog.FileName;
                
                // Auto-fill game name if empty
                if (string.IsNullOrWhiteSpace(GameNameTextBox.Text))
                {
                    string fileName = System.IO.Path.GetFileNameWithoutExtension(openFileDialog.FileName);
                    GameNameTextBox.Text = fileName;
                }
            }
        }

        private void AddGame_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(GameNameTextBox.Text))
            {
                MessageBox.Show("Please enter a game name.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                GameNameTextBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(GamePathTextBox.Text))
            {
                MessageBox.Show("Please select a game executable.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
