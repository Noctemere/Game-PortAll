using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace GamePortAll
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<Game> games;
        private readonly string dataFilePath;
        private readonly string appDataPath;
        private readonly string iconsDir;

        public MainWindow()
        {
            InitializeComponent();
            
            // Set up data file path
            appDataPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), 
                "GamePortAll"
            );
            Directory.CreateDirectory(appDataPath);
            iconsDir = Path.Combine(appDataPath, "icons");
            Directory.CreateDirectory(iconsDir);
            dataFilePath = Path.Combine(appDataPath, "games.json");

            // Initialize and load games
            games = new ObservableCollection<Game>();
            LoadGames();
            GamesList.ItemsSource = games;
            UpdateEmptyState();
            ShowGameLibrary();
        }

        private void ShowGameLibrary()
        {
            GameListView.Visibility = Visibility.Visible;
            AddGameView.Visibility = Visibility.Collapsed;
            BackButton.Visibility = Visibility.Collapsed;
            AddGameButton.Visibility = Visibility.Visible;
            TitleText.Text = "🎮 Game Port-All";
            UpdateEmptyState();
        }

        private void ShowAddGameView()
        {
            GameListView.Visibility = Visibility.Collapsed;
            AddGameView.Visibility = Visibility.Visible;
            BackButton.Visibility = Visibility.Visible;
            AddGameButton.Visibility = Visibility.Collapsed;
            TitleText.Text = "Add New Game";
            EmptyState.Visibility = Visibility.Collapsed;
            
            // Clear previous inputs
            GameNameTextBox.Clear();
            GamePathTextBox.Clear();
            GameIconTextBox.Clear();
            GameIconPreview.Source = null;
            GameNameTextBox.Focus();
        }

        private void AddGame_Click(object sender, RoutedEventArgs e)
        {
            ShowAddGameView();
        }

        private void BackToLibrary_Click(object sender, RoutedEventArgs e)
        {
            ShowGameLibrary();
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
                    string fileName = Path.GetFileNameWithoutExtension(openFileDialog.FileName);
                    GameNameTextBox.Text = fileName;
                }
            }
        }

        private void BrowseIcon_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Title = "Select Game Icon",
                Filter = "Image Files (*.png;*.jpg;*.jpeg;*.ico;*.bmp)|*.png;*.jpg;*.jpeg;*.ico;*.bmp|All Files (*.*)|*.*",
                FilterIndex = 1
            };

            if (openFileDialog.ShowDialog() == true)
            {
                GameIconTextBox.Text = openFileDialog.FileName;
                
                // Update preview
                try
                {
                    var bitmap = new System.Windows.Media.Imaging.BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(openFileDialog.FileName);
                    bitmap.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    GameIconPreview.Source = bitmap;
                }
                catch
                {
                    GameIconPreview.Source = null;
                }
            }
        }

        private void ConfirmAddGame_Click(object sender, RoutedEventArgs e)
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

            var game = new Game
            {
                Name = GameNameTextBox.Text,
                Path = GamePathTextBox.Text,
                IconPath = string.Empty
            };

            // If user picked an icon, copy it into app data icons folder and store the new path
            if (!string.IsNullOrWhiteSpace(GameIconTextBox.Text) && File.Exists(GameIconTextBox.Text))
            {
                try
                {
                    string src = GameIconTextBox.Text;
                    string ext = System.IO.Path.GetExtension(src);
                    string fileName = Guid.NewGuid().ToString() + ext;
                    string dest = Path.Combine(iconsDir, fileName);
                    File.Copy(src, dest, true);
                    game.IconPath = dest;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to copy icon: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    game.IconPath = string.Empty;
                }
            }

            games.Add(game);
            SaveGames();
            ShowGameLibrary();
        }

        private void CancelAddGame_Click(object sender, RoutedEventArgs e)
        {
            ShowGameLibrary();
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
                    string json = File.ReadAllText(dataFilePath);
                    var list = JsonSerializer.Deserialize<List<Game>>(json);
                    if (list != null)
                    {
                        foreach (var g in list)
                        {
                            // If icon path exists but file missing, clear it
                            if (!string.IsNullOrWhiteSpace(g.IconPath) && !File.Exists(g.IconPath))
                                g.IconPath = string.Empty;
                            games.Add(g);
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
                var list = new List<Game>(games);
                var json = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(dataFilePath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving games: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void UpdateEmptyState()
        {
            EmptyState.Visibility = games.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void TitleBar_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                Maximize_Click(sender, e);
            }
            else
            {
                DragMove();
            }
        }

        private void Minimize_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void Maximize_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }

    public class Game
    {
        public string Name { get; set; } = string.Empty;
        public string Path { get; set; } = string.Empty;
        public string IconPath { get; set; } = string.Empty;
    }
}
