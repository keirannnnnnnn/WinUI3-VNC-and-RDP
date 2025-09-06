using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Shapes;
using Microsoft.UI.Xaml.Automation;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Windows.Storage.Pickers;
using WinRT.Interop;

namespace Windows_VNC_and_RDP_1
{
    public sealed partial class MainWindow : Window
    {
        private ObservableCollection<ConnectionItem> connections = new();
        private ObservableCollection<ConnectionItem> favoriteConnections = new();
        private string savePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VncRdpLauncher", "connections.json");
        private string currentPage = "Favorites";

        public MainWindow()
        {
            this.InitializeComponent();
            LoadConnections();
            CreateSampleData();
            UpdateUI();
        }

        private void CreateSampleData()
        {
            if (connections.Count == 0)
            {
                // Add some sample connections
                connections.Add(new ConnectionItem
                {
                    Name = "My Cloud PC",
                    Description = "8vCPU | 32GB | 512GB",
                    ConnectionType = ConnectionType.RDP,
                    Host = "cloudpc.example.com",
                    Port = 3389,
                    Username = "user@example.com",
                    IsFavorite = true,
                    BackgroundColor = "#4A90E2"
                });

                connections.Add(new ConnectionItem
                {
                    Name = "Contoso full desktop - Alice",
                    Description = "Contoso north",
                    ConnectionType = ConnectionType.RDP,
                    Host = "contoso-desktop.contoso.com",
                    Port = 3389,
                    Username = "alice@contoso.com",
                    IsFavorite = true,
                    BackgroundColor = "#E24A90"
                });

                connections.Add(new ConnectionItem
                {
                    Name = "Contoso CPC US West - Alice",
                    Description = "GPU Standard",
                    ConnectionType = ConnectionType.RDP,
                    Host = "contoso-gpu-west.contoso.com",
                    Port = 3389,
                    Username = "alice@contoso.com",
                    IsFavorite = true,
                    BackgroundColor = "#2B4A6B"
                });

                connections.Add(new ConnectionItem
                {
                    Name = "Development Server",
                    Description = "VNC Development",
                    ConnectionType = ConnectionType.VNC,
                    Host = "dev-server.local",
                    Port = 5900,
                    Username = "developer",
                    IsFavorite = false,
                    BackgroundColor = "#4A904A"
                });

                SaveConnections();
            }
        }

        private void UpdateUI()
        {
            UpdateFavoriteConnections();
            PopulateDevicesPanel();
            PopulateAppsPanel();
        }

        private void UpdateFavoriteConnections()
        {
            favoriteConnections.Clear();
            foreach (var connection in connections)
            {
                if (connection.IsFavorite)
                {
                    favoriteConnections.Add(connection);
                }
            }
        }

        private void PopulateDevicesPanel()
        {
            DevicesPanel.Children.Clear();
            
            foreach (var connection in favoriteConnections)
            {
                var card = CreateDeviceCard(connection);
                DevicesPanel.Children.Add(card);
            }
        }

        private void PopulateAppsPanel()
        {
            AppsPanel.Children.Clear();
            
            // Add some sample app shortcuts
            var apps = new[]
            {
                new { Name = "Word", Icon = "W", Color = "#2B579A" },
                new { Name = "Excel", Icon = "X", Color = "#217346" },
                new { Name = "PowerPoint", Icon = "P", Color = "#D24726" },
                new { Name = "Outlook", Icon = "O", Color = "#0078D4" },
                new { Name = "Teams", Icon = "T", Color = "#6264A7" }
            };

            foreach (var app in apps)
            {
                var card = CreateAppCard(app.Name, app.Icon, app.Color);
                AppsPanel.Children.Add(card);
            }
        }

        private Border CreateDeviceCard(ConnectionItem connection)
        {
            var card = new Border
            {
                Style = (Style)Resources["DeviceCardStyle"]
            };

            var grid = new Grid();
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            // Background gradient
            var background = new Rectangle
            {
                Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString(connection.BackgroundColor))
            };
            Grid.SetRowSpan(background, 3);
            grid.Children.Add(background);

            // Connection name
            var nameText = new TextBlock
            {
                Text = connection.Name,
                FontSize = 18,
                FontWeight = Microsoft.UI.Text.FontWeights.SemiBold,
                Foreground = new SolidColorBrush(Colors.White),
                Margin = new Thickness(0, 0, 0, 8),
                TextWrapping = TextWrapping.Wrap
            };
            Grid.SetRow(nameText, 1);
            grid.Children.Add(nameText);

            // Connection description
            var descText = new TextBlock
            {
                Text = connection.Description,
                FontSize = 14,
                Foreground = new SolidColorBrush(Colors.White),
                Opacity = 0.9,
                TextWrapping = TextWrapping.Wrap
            };
            Grid.SetRow(descText, 2);
            grid.Children.Add(descText);

            // Options button
            var optionsButton = new Button
            {
                Content = new FontIcon { Glyph = "\uE712", FontSize = 16 },
                Background = new SolidColorBrush(Colors.Transparent),
                BorderThickness = new Thickness(0),
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(0, 8, 8, 0),
                Tag = connection
            };
            optionsButton.Click += OptionsButton_Click;
            grid.Children.Add(optionsButton);

            card.Child = grid;
            card.Tapped += (s, e) => LaunchConnection(connection);
            
            return card;
        }

        private Border CreateAppCard(string name, string icon, string color)
        {
            var card = new Border
            {
                Style = (Style)Resources["AppCardStyle"]
            };

            var stackPanel = new StackPanel
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            var iconText = new TextBlock
            {
                Text = icon,
                FontSize = 24,
                FontWeight = Microsoft.UI.Text.FontWeights.Bold,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(color)),
                HorizontalAlignment = HorizontalAlignment.Center
            };

            var nameText = new TextBlock
            {
                Text = name,
                FontSize = 12,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#6B6B6B")),
                HorizontalAlignment = HorizontalAlignment.Center,
                TextWrapping = TextWrapping.Wrap
            };

            stackPanel.Children.Add(iconText);
            stackPanel.Children.Add(nameText);

            card.Child = stackPanel;
            card.Tapped += (s, e) => LaunchApp(name);
            
            return card;
        }

        private void LaunchConnection(ConnectionItem connection)
        {
            try
            {
                if (connection.ConnectionType == ConnectionType.VNC)
                {
                    // Launch UltraVNC viewer
                    var vncPath = @"C:\Program Files\UltraVNC\vncviewer.exe";
                    if (File.Exists(vncPath))
                    {
                        Process.Start(new ProcessStartInfo
                        {
                            FileName = vncPath,
                            Arguments = $"{connection.Host}:{connection.Port}",
                            UseShellExecute = true
                        });
                    }
                    else
                    {
                        ShowErrorDialog("UltraVNC viewer not found. Please install UltraVNC or update the path in settings.");
                    }
                }
                else if (connection.ConnectionType == ConnectionType.RDP)
                {
                    // Create temporary RDP file and launch
                    var rdpContent = CreateRdpFileContent(connection);
                    var tempRdpPath = Path.GetTempFileName() + ".rdp";
                    File.WriteAllText(tempRdpPath, rdpContent);
                    
                        Process.Start(new ProcessStartInfo
                        {
                            FileName = "mstsc.exe",
                        Arguments = $"\"{tempRdpPath}\"",
                            UseShellExecute = true
                        });
                    }
                }
                catch (Exception ex)
            {
                ShowErrorDialog($"Error launching connection: {ex.Message}");
            }
        }

        private string CreateRdpFileContent(ConnectionItem connection)
        {
            return $@"full address:s:{connection.Host}:{connection.Port}
username:s:{connection.Username}
screen mode id:i:2
use multimon:i:0
desktopwidth:i:1920
desktopheight:i:1080
session bpp:i:32
winposstr:s:0,3,0,0,800,600
compression:i:1
keyboardhook:i:2
audiocapturemode:i:0
videoplaybackmode:i:1
connection type:i:7
networkautodetect:i:1
bandwidthautodetect:i:1
displayconnectionbar:i:1
enableworkspacereconnect:i:0
disable wallpaper:i:0
allow font smoothing:i:0
allow desktop composition:i:0
disable full window drag:i:1
disable menu anims:i:1
disable themes:i:0
disable cursor setting:i:0
bitmapcachepersistenable:i:1
full address:s:{connection.Host}:{connection.Port}
audiomode:i:0
redirectprinters:i:1
redirectcomports:i:0
redirectsmartcards:i:1
redirectclipboard:i:1
redirectposdevices:i:0
autoreconnection enabled:i:1
authentication level:i:2
prompt for credentials:i:0
negotiate security layer:i:1
remoteapplicationmode:i:0
alternate shell:s:
shell working directory:s:
gatewayhostname:s:
gatewayusagemethod:i:4
gatewaycredentialssource:i:4
gatewayprofileusagemethod:i:0
promptcredentialonce:i:0
gatewaybrokeringtype:i:0
use redirection server name:i:0
rdgiskdcproxy:i:0
kdcproxyname:s:";
        }

        private void LaunchApp(string appName)
        {
            try
            {
                var processName = appName.ToLower() switch
                {
                    "word" => "winword",
                    "excel" => "excel",
                    "powerpoint" => "powerpnt",
                    "outlook" => "outlook",
                    "teams" => "ms-teams",
                    _ => appName.ToLower()
                };

                Process.Start(new ProcessStartInfo
                {
                    FileName = processName,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                ShowErrorDialog($"Error launching {appName}: {ex.Message}");
            }
        }

        private async void ShowErrorDialog(string message)
                {
                    var dialog = new ContentDialog
                    {
                        Title = "Error",
                Content = message,
                        CloseButtonText = "OK",
                        XamlRoot = this.Content.XamlRoot
                    };
            await dialog.ShowAsync();
        }

        // Event Handlers
        private void NavigationButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string page)
            {
                currentPage = page;
                UpdateNavigationUI();
                UpdateContentVisibility();
            }
        }

        private void UpdateNavigationUI()
        {
            // Reset all buttons to normal style
            FavoritesButton.Style = (Style)Resources["NavigationButtonStyle"];
            DevicesButton.Style = (Style)Resources["NavigationButtonStyle"];
            AppsButton.Style = (Style)Resources["NavigationButtonStyle"];

            // Update button content colors
            UpdateButtonContent(FavoritesButton, currentPage == "Favorites");
            UpdateButtonContent(DevicesButton, currentPage == "Devices");
            UpdateButtonContent(AppsButton, currentPage == "Apps");

            // Set selected button style
            switch (currentPage)
            {
                case "Favorites":
                    FavoritesButton.Style = (Style)Resources["SelectedNavigationButtonStyle"];
                    PageTitle.Text = "Favorites";
                    break;
                case "Devices":
                    DevicesButton.Style = (Style)Resources["SelectedNavigationButtonStyle"];
                    PageTitle.Text = "All Devices";
                    break;
                case "Apps":
                    AppsButton.Style = (Style)Resources["SelectedNavigationButtonStyle"];
                    PageTitle.Text = "All Apps";
                    break;
            }
        }

        private void UpdateButtonContent(Button button, bool isSelected)
        {
            if (button.Content is StackPanel panel && panel.Children.Count >= 2)
            {
                var icon = panel.Children[0] as FontIcon;
                var text = panel.Children[1] as TextBlock;
                
                if (isSelected)
                {
                    icon.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0078D4"));
                    text.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0078D4"));
                }
                else
                {
                    icon.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#6B6B6B"));
                    text.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#6B6B6B"));
                }
            }
        }

        private void UpdateContentVisibility()
        {
            FavoritesContent.Visibility = currentPage == "Favorites" ? Visibility.Visible : Visibility.Collapsed;
            DevicesContent.Visibility = currentPage == "Devices" ? Visibility.Visible : Visibility.Collapsed;
            AppsContent.Visibility = currentPage == "Apps" ? Visibility.Visible : Visibility.Collapsed;

            if (currentPage == "Devices")
            {
                PopulateAllDevicesList();
            }
            else if (currentPage == "Apps")
            {
                PopulateAllAppsList();
            }
        }

        private void PopulateAllDevicesList()
        {
            AllDevicesList.ItemsSource = connections;
        }

        private void PopulateAllAppsList()
        {
            // For now, just show the same apps
            AllAppsList.ItemsSource = new[] { "Word", "Excel", "PowerPoint", "Outlook", "Teams" };
        }

        private async void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddConnectionDialog();
            dialog.XamlRoot = this.Content.XamlRoot;
            
            var result = await dialog.ShowAsync();
            if (result == ContentDialogResult.Primary && dialog.ConnectionItem != null)
            {
                connections.Add(dialog.ConnectionItem);
                SaveConnections();
                UpdateUI();
            }
        }

        private void OptionsButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is ConnectionItem connection)
            {
                // Show context menu or options dialog
                ShowConnectionOptions(connection);
            }
        }

        private async void ShowConnectionOptions(ConnectionItem connection)
        {
            var menu = new MenuFlyout();
            
            var editItem = new MenuFlyoutItem { Text = "Edit" };
            editItem.Click += (s, e) => EditConnection(connection);
            menu.Items.Add(editItem);
            
            var toggleFavoriteItem = new MenuFlyoutItem 
            { 
                Text = connection.IsFavorite ? "Remove from Favorites" : "Add to Favorites" 
            };
            toggleFavoriteItem.Click += (s, e) => ToggleFavorite(connection);
            menu.Items.Add(toggleFavoriteItem);
            
            var deleteItem = new MenuFlyoutItem { Text = "Delete" };
            deleteItem.Click += (s, e) => DeleteConnection(connection);
            menu.Items.Add(deleteItem);
            
            // Show menu at cursor position
            menu.ShowAt(null);
        }

        private async void EditConnection(ConnectionItem connection)
        {
            var dialog = new AddConnectionDialog(connection);
            dialog.XamlRoot = this.Content.XamlRoot;
            
            var result = await dialog.ShowAsync();
            if (result == ContentDialogResult.Primary)
            {
                SaveConnections();
                UpdateUI();
            }
        }

        private void ToggleFavorite(ConnectionItem connection)
        {
            connection.IsFavorite = !connection.IsFavorite;
            SaveConnections();
            UpdateUI();
        }

        private void DeleteConnection(ConnectionItem connection)
        {
            connections.Remove(connection);
            SaveConnections();
            UpdateUI();
        }

        // Other event handlers
        private void SeeAllDevices_Click(object sender, RoutedEventArgs e)
        {
            currentPage = "Devices";
            UpdateNavigationUI();
            UpdateContentVisibility();
        }

        private void SeeAllApps_Click(object sender, RoutedEventArgs e)
        {
            currentPage = "Apps";
            UpdateNavigationUI();
            UpdateContentVisibility();
        }

        private void DevicesPrev_Click(object sender, RoutedEventArgs e) { }
        private void DevicesNext_Click(object sender, RoutedEventArgs e) { }
        private void AppsPrev_Click(object sender, RoutedEventArgs e) { }
        private void AppsNext_Click(object sender, RoutedEventArgs e) { }
        private void UserProfileButton_Click(object sender, RoutedEventArgs e) { }
        private void HelpButton_Click(object sender, RoutedEventArgs e) { }
        private void NotificationsButton_Click(object sender, RoutedEventArgs e) { }
        private void SettingsButton_Click(object sender, RoutedEventArgs e) { }
        private void FeedbackButton_Click(object sender, RoutedEventArgs e) { }

        private void SaveConnections()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(savePath)!);
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(savePath, JsonSerializer.Serialize(connections, options));
        }

        private void LoadConnections()
        {
            if (File.Exists(savePath))
            {
                try
            {
                var data = File.ReadAllText(savePath);
                var loaded = JsonSerializer.Deserialize<ObservableCollection<ConnectionItem>>(data);
                if (loaded != null)
                {
                        connections.Clear();
                    foreach (var item in loaded)
                        connections.Add(item);
                    }
                }
                catch (Exception ex)
                {
                    // Handle deserialization errors
                    System.Diagnostics.Debug.WriteLine($"Error loading connections: {ex.Message}");
                }
            }
        }
    }

    public class ConnectionItem
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public ConnectionType ConnectionType { get; set; }
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool IsFavorite { get; set; }
        public string BackgroundColor { get; set; } = "#4A90E2";
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime LastUsed { get; set; }
    }

    public enum ConnectionType
    {
        RDP,
        VNC
    }
}