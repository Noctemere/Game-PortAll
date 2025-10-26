using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace GamePortAll
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<Game> games;
        private readonly string dataFilePath;

        public MainWindow()
        {
            InitializeComponent();
            
            // Set up data file path
            string appDataPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), 
                "GamePortAll"
            );
            Directory.CreateDirectory(appDataPath);
            dataFilePath = Path.Combine(appDataPath, "games.txt");

            // Initialize and load games
            games = new ObservableCollection<Game>();
            LoadGames();
            GamesList.ItemsSource = games;
            UpdateEmptyState();
        }

        private void AddGame_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddGameDialog();
            if (dialog.ShowDialog() == true)
            {
                var game = new Game
                {
                    Name = dialog.GameName,
                    Path = dialog.GamePath
                };
                
                games.Add(game);
                SaveGames();
                UpdateEmptyState();
            }
        }

        private void LaunchGame_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Game game)
            {
                try
                {
                    if (File.Exists(game.Path))
                    {
                        Process.Start(new ProcessStartInfo
                        {
                            FileName = game.Path,
                            UseShellExecute = true,
                            WorkingDirectory = Path.GetDirectoryName(game.Path)
                        });
                        
                        MessageBox.Show($"Launching {game.Name}...", "Game Launcher", 
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show($"Game executable not found:\n{game.Path}", "Error", 
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to launch game:\n{ex.Message}", "Error", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void DeleteGame_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Game game)
            {
                var result = MessageBox.Show(
                    $"Are you sure you want to remove '{game.Name}' from your library?\n\n(This won't delete the actual game files)", 
                    "Confirm Deletion", 
                    MessageBoxButton.YesNo, 
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    games.Remove(game);
                    SaveGames();
                    UpdateEmptyState();
                }
            }
        }

        private void LoadGames()
        {
            if (File.Exists(dataFilePath))
            {
                try
                {
                    string[] lines = File.ReadAllLines(dataFilePath);
                    for (int i = 0; i < lines.Length; i += 2)
                    {
                        if (i + 1 < lines.Length)
                        {
                            games.Add(new Game
                            {
                                Name = lines[i],
                                Path = lines[i + 1]
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading games: {ex.Message}", "Error", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void SaveGames()
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(dataFilePath))
                {
                    foreach (var game in games)
                    {
                        writer.WriteLine(game.Name);
                        writer.WriteLine(game.Path);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving games: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateEmptyState()
        {
            EmptyState.Visibility = games.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }
    }

    public class Game
    {
        public string Name { get; set; } = string.Empty;
        public string Path { get; set; } = string.Empty;
    }
}
