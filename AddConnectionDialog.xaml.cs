using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using System;

namespace Windows_VNC_and_RDP_1
{
    public sealed partial class AddConnectionDialog : ContentDialog
    {
        public ConnectionItem? ConnectionItem { get; private set; }
        private bool isEditing = false;

        public AddConnectionDialog(ConnectionItem? existingConnection = null)
        {
            this.InitializeComponent();
            
            if (existingConnection != null)
            {
                isEditing = true;
                this.Title = "Edit Connection";
                LoadExistingConnection(existingConnection);
            }
        }

        private void LoadExistingConnection(ConnectionItem connection)
        {
            // Set connection type
            ConnectionTypeComboBox.SelectedIndex = connection.ConnectionType == ConnectionType.RDP ? 0 : 1;
            
            // Set other fields
            NameTextBox.Text = connection.Name;
            DescriptionTextBox.Text = connection.Description;
            HostTextBox.Text = connection.Host;
            PortTextBox.Text = connection.Port.ToString();
            UsernameTextBox.Text = connection.Username;
            PasswordBox.Password = connection.Password;
            FavoriteCheckBox.IsChecked = connection.IsFavorite;
            
            // Set color
            for (int i = 0; i < ColorComboBox.Items.Count; i++)
            {
                if (ColorComboBox.Items[i] is ComboBoxItem item && 
                    item.Tag?.ToString() == connection.BackgroundColor)
                {
                    ColorComboBox.SelectedIndex = i;
                    break;
                }
            }
        }

        private void ConnectionTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ConnectionTypeComboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                if (selectedItem.Tag?.ToString() == "RDP")
                {
                    PortTextBox.Text = "3389";
                }
                else if (selectedItem.Tag?.ToString() == "VNC")
                {
                    PortTextBox.Text = "5900";
                }
            }
        }

        private void NameTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ValidateForm();
        }

        private void DescriptionTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ValidateForm();
        }

        private void HostTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ValidateForm();
        }

        private void PortTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ValidateForm();
        }

        private void UsernameTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ValidateForm();
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            ValidateForm();
        }

        private void ColorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ValidateForm();
        }

        private void FavoriteCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            ValidateForm();
        }

        private void FavoriteCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            ValidateForm();
        }

        private void ValidateForm()
        {
            bool isValid = !string.IsNullOrWhiteSpace(NameTextBox.Text) &&
                          !string.IsNullOrWhiteSpace(HostTextBox.Text) &&
                          !string.IsNullOrWhiteSpace(PortTextBox.Text) &&
                          int.TryParse(PortTextBox.Text, out int port) &&
                          port > 0 && port <= 65535;

            this.IsPrimaryButtonEnabled = isValid;
        }

        protected override void OnPrimaryButtonClick(ContentDialogButtonClickEventArgs args)
        {
            if (ValidateAndCreateConnection())
            {
                base.OnPrimaryButtonClick(args);
            }
            else
            {
                args.Cancel = true;
            }
        }

        private bool ValidateAndCreateConnection()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(NameTextBox.Text) ||
                    string.IsNullOrWhiteSpace(HostTextBox.Text) ||
                    string.IsNullOrWhiteSpace(PortTextBox.Text))
                {
                    return false;
                }

                if (!int.TryParse(PortTextBox.Text, out int port) || port <= 0 || port > 65535)
                {
                    return false;
                }

                var connectionType = ConnectionTypeComboBox.SelectedItem is ComboBoxItem selectedItem &&
                                   selectedItem.Tag?.ToString() == "VNC" ? ConnectionType.VNC : ConnectionType.RDP;

                var backgroundColor = ColorComboBox.SelectedItem is ComboBoxItem colorItem &&
                                    colorItem.Tag is string color ? color : "#4A90E2";

                ConnectionItem = new ConnectionItem
                {
                    Name = NameTextBox.Text.Trim(),
                    Description = DescriptionTextBox.Text.Trim(),
                    ConnectionType = connectionType,
                    Host = HostTextBox.Text.Trim(),
                    Port = port,
                    Username = UsernameTextBox.Text.Trim(),
                    Password = PasswordBox.Password,
                    IsFavorite = FavoriteCheckBox.IsChecked == true,
                    BackgroundColor = backgroundColor,
                    CreatedDate = isEditing ? ConnectionItem?.CreatedDate ?? DateTime.Now : DateTime.Now,
                    LastUsed = DateTime.Now
                };

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
