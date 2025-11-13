using System.Windows;
using System.Windows.Controls;
using System.IO;
using System.Runtime.InteropServices;

namespace SetupManager;

public partial class PathPage : Page
{
    public string SelectedPath => pathTextBox.Text;

    public PathPage()
    {
        InitializeComponent();
        UpdateSpaceInfo();
    }

    private void BrowseButton_Click(object sender, RoutedEventArgs e)
    {
        var selectedPath = BrowseForFolder("Select Installation Directory", pathTextBox.Text);
        if (!string.IsNullOrEmpty(selectedPath))
        {
            pathTextBox.Text = selectedPath;
            UpdateSpaceInfo();
        }
    }

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern int SHGetKnownFolderPath(ref Guid rfid, uint dwFlags, IntPtr hToken, out string pszPath);

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern int SHCreateItemFromParsingName(string pszPath, IntPtr pbc, ref Guid riid, out IntPtr ppv);

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern int SHOpenFolderAndSelectItems(IntPtr pidlFolder, uint cidl, IntPtr apidl, uint dwFlags);

    private string BrowseForFolder(string title, string initialPath)
    {
        try
        {
            // Try to use a simple approach - show common paths
            var commonPaths = new[]
            {
                @"C:\Program Files",
                @"C:\Program Files (x86)",
                @"C:\Users\" + Environment.UserName + @"\AppData\Local",
                @"D:\Program Files",
                @"E:\Program Files"
            };

            // For now, just show a selection dialog with common paths
            var pathDialog = new Window
            {
                Title = title,
                Width = 400,
                Height = 300,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = Window.GetWindow(this),
                Background = System.Windows.Media.Brushes.White
            };

            var stackPanel = new StackPanel { Margin = new Thickness(10) };
            var listBox = new ListBox { Height = 200 };

            foreach (var path in commonPaths)
            {
                if (Directory.Exists(path))
                {
                    listBox.Items.Add(path);
                }
            }

            // Add current path if it exists
            if (!string.IsNullOrEmpty(initialPath) && Directory.Exists(initialPath))
            {
                listBox.Items.Insert(0, initialPath);
                listBox.SelectedIndex = 0;
            }

            var okButton = new Button
            {
                Content = "Select",
                Width = 80,
                Margin = new Thickness(0, 10, 0, 0),
                HorizontalAlignment = HorizontalAlignment.Right
            };

            okButton.Click += (s, e) =>
            {
                pathDialog.DialogResult = true;
                pathDialog.Close();
            };

            var cancelButton = new Button
            {
                Content = "Cancel",
                Width = 80,
                Margin = new Thickness(0, 10, 10, 0),
                HorizontalAlignment = HorizontalAlignment.Right
            };

            cancelButton.Click += (s, e) =>
            {
                pathDialog.DialogResult = false;
                pathDialog.Close();
            };

            stackPanel.Children.Add(new TextBlock { Text = "Select installation folder:", Margin = new Thickness(0, 0, 0, 5) });
            stackPanel.Children.Add(listBox);

            var buttonPanel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
            buttonPanel.Children.Add(cancelButton);
            buttonPanel.Children.Add(okButton);
            stackPanel.Children.Add(buttonPanel);

            pathDialog.Content = stackPanel;

            if (pathDialog.ShowDialog() == true && listBox.SelectedItem != null)
            {
                return listBox.SelectedItem.ToString();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error browsing folders: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        return null;
    }

    private void UpdateSpaceInfo()
    {
        try
        {
            var drive = Path.GetPathRoot(pathTextBox.Text);
            if (!string.IsNullOrEmpty(drive))
            {
                var driveInfo = new DriveInfo(drive);
                var availableSpace = driveInfo.AvailableFreeSpace / (1024 * 1024 * 1024.0); // GB
                var totalSpace = driveInfo.TotalSize / (1024 * 1024 * 1024.0); // GB

                spaceInfoText.Text = $"Available space: {availableSpace:F1} GB of {totalSpace:F1} GB\n" +
                                   "Required space: ~50 MB for MyNotes installation";
            }
        }
        catch
        {
            spaceInfoText.Text = "Unable to determine available space";
        }
    }
}
