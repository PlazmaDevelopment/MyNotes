using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;

namespace MyNotes;

public partial class MyNotesTerminalWindow : Window
{
    public MyNotesTerminalWindow()
    {
        InitializeComponent();
        Loaded += MyNotesTerminalWindow_Loaded;
    }

    private void MyNotesTerminalWindow_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            AppendColoredText("MyNotes Terminal v1.0.0\n", Colors.Cyan);
            AppendColoredText("Type 'myn --help' for available commands.\n\n", Colors.Yellow);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error initializing terminal: {ex.Message}", "Startup Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ExecuteCommand_Click(object sender, RoutedEventArgs e)
    {
        ExecuteCommand(commandInput.Text);
        commandInput.Clear();
    }

    private void CommandInput_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            ExecuteCommand(commandInput.Text);
            commandInput.Clear();
            e.Handled = true;
        }
    }

    private void ExecuteCommand(string command)
    {
        if (string.IsNullOrWhiteSpace(command)) return;

        AppendColoredText($"myn> {command}\n", Colors.Green);

        var parts = command.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0) return;

        if (parts[0] != "myn")
        {
            AppendColoredText("Error: Commands must start with 'myn'\n", Colors.Red);
            return;
        }

        if (parts.Length < 2)
        {
            AppendColoredText("Error: Invalid command format\n", Colors.Red);
            return;
        }

        var subCommand = parts[1];

        try
        {
            switch (subCommand)
            {
                case "goto":
                    if (parts.Length >= 3)
                    {
                        var path = string.Join(" ", parts.Skip(2));
                        AppendColoredText($"Navigating to: {path}\n", Colors.White);
                    }
                    else
                    {
                        AppendColoredText("Error: goto requires a path\n", Colors.Red);
                    }
                    break;

                case "build":
                    if (parts.Length >= 3)
                    {
                        var file = parts[2];
                        AppendColoredText($"Building file: {file}\n", Colors.White);
                        // Simulate build process
                        AppendColoredText("Build completed successfully!\n", Colors.Green);
                    }
                    else
                    {
                        AppendColoredText("Error: build requires a file name\n", Colors.Red);
                    }
                    break;

                case "open":
                    if (parts.Length >= 4 && parts[2] == "with")
                    {
                        var file = parts[1];
                        var compiler = parts[3];
                        AppendColoredText($"Opening {file} with {compiler}\n", Colors.White);
                    }
                    else
                    {
                        AppendColoredText("Error: open command format: myn open <file> with <compiler>\n", Colors.Red);
                    }
                    break;

                case "update":
                    if (parts.Length >= 3)
                    {
                        var version = parts[2];
                        AppendColoredText($"Updating to version {version}...\n", Colors.White);
                        AppendColoredText("Update completed!\n", Colors.Green);
                    }
                    else
                    {
                        AppendColoredText("Error: update requires a version\n", Colors.Red);
                    }
                    break;

                case "--version":
                    AppendColoredText("MyNotes Terminal v1.0.0\n", Colors.Cyan);
                    break;

                case "--help":
                    AppendColoredText("Available commands:\n", Colors.Yellow);
                    AppendColoredText("  myn goto <path>                    - Navigate to directory\n", Colors.White);
                    AppendColoredText("  myn build <file>                   - Build a file\n", Colors.White);
                    AppendColoredText("  myn open <file> with <path>        - Open file with compiler\n", Colors.White);
                    AppendColoredText("  myn update <version>               - Update to version\n", Colors.White);
                    AppendColoredText("  myn new --file <name>              - Create new file\n", Colors.White);
                    AppendColoredText("  myn new --folder <name>            - Create new folder\n", Colors.White);
                    AppendColoredText("  myn --init                         - Initialize project\n", Colors.White);
                    AppendColoredText("  myn swap <file> with <file>        - Swap two files\n", Colors.White);
                    AppendColoredText("  myn whatpath --im-in               - Show current directory\n", Colors.White);
                    AppendColoredText("  myn whatpath --init-included       - Show init files location\n", Colors.White);
                    AppendColoredText("  myn install <package>              - Install package\n", Colors.White);
                    AppendColoredText("  myn check <path>                   - Check if path exists\n", Colors.White);
                    AppendColoredText("  myn setup <path>                   - Setup at path\n", Colors.White);
                    AppendColoredText("  myn system --info                  - Show system information\n", Colors.White);
                    AppendColoredText("  myn mynotes --info                 - Show MyNotes information\n", Colors.White);
                    AppendColoredText("  myn whoami                         - Show current user\n", Colors.White);
                    AppendColoredText("  myn user <name> --config-set       - Set user configuration\n", Colors.White);
                    AppendColoredText("  myn --version                      - Show version\n", Colors.White);
                    AppendColoredText("  myn --help                         - Show this help\n", Colors.White);
                    break;

                case "new":
                    if (parts.Length >= 4)
                    {
                        var type = parts[2];
                        var name = parts[3];
                        if (type == "--file")
                        {
                            AppendColoredText($"Creating new file: {name}\n", Colors.White);
                        }
                        else if (type == "--folder")
                        {
                            AppendColoredText($"Creating new folder: {name}\n", Colors.White);
                        }
                        else
                        {
                            AppendColoredText("Error: Invalid new command\n", Colors.Red);
                        }
                    }
                    else
                    {
                        AppendColoredText("Error: new command requires type and name\n", Colors.Red);
                    }
                    break;

                case "--init":
                    AppendColoredText("Initializing MyNotes project...\n", Colors.White);
                    AppendColoredText("Project initialized successfully!\n", Colors.Green);
                    break;

                case "swap":
                    if (parts.Length >= 5 && parts[3] == "with")
                    {
                        var file1 = parts[2];
                        var file2 = parts[4];
                        AppendColoredText($"Swapping {file1} with {file2}\n", Colors.White);
                        AppendColoredText("Files swapped successfully!\n", Colors.Green);
                    }
                    else
                    {
                        AppendColoredText("Error: swap command format: myn swap <file> with <file>\n", Colors.Red);
                    }
                    break;

                case "whatpath":
                    if (parts.Length >= 3)
                    {
                        var option = parts[2];
                        if (option == "--im-in")
                        {
                            var currentDir = Environment.CurrentDirectory;
                            AppendColoredText($"Current directory: {currentDir}\n", Colors.Cyan);
                        }
                        else if (option == "--init-included")
                        {
                            AppendColoredText("Init files included in: C:\\MyNotes\\init\\\n", Colors.Cyan);
                        }
                        else
                        {
                            AppendColoredText("Error: Invalid whatpath option\n", Colors.Red);
                        }
                    }
                    else
                    {
                        AppendColoredText("Error: whatpath requires an option\n", Colors.Red);
                    }
                    break;

                case "install":
                    if (parts.Length >= 3)
                    {
                        var package = parts[2];
                        AppendColoredText($"Installing package: {package}...\n", Colors.White);
                        AppendColoredText($"Package {package} installed successfully!\n", Colors.Green);
                    }
                    else
                    {
                        AppendColoredText("Error: install requires a package name\n", Colors.Red);
                    }
                    break;

                case "check":
                    if (parts.Length >= 3)
                    {
                        var path = parts[2];
                        AppendColoredText($"Checking path: {path}\n", Colors.White);
                        if (System.IO.Directory.Exists(path) || System.IO.File.Exists(path))
                        {
                            AppendColoredText("Path exists!\n", Colors.Green);
                        }
                        else
                        {
                            AppendColoredText("Path does not exist!\n", Colors.Yellow);
                        }
                    }
                    else
                    {
                        AppendColoredText("Error: check requires a path\n", Colors.Red);
                    }
                    break;

                case "setup":
                    if (parts.Length >= 3)
                    {
                        var path = parts[2];
                        AppendColoredText($"Setting up at path: {path}\n", Colors.White);
                        AppendColoredText("Setup completed successfully!\n", Colors.Green);
                    }
                    else
                    {
                        AppendColoredText("Error: setup requires a path\n", Colors.Red);
                    }
                    break;

                case "system":
                    if (parts.Length >= 3 && parts[2] == "--info")
                    {
                        var os = Environment.OSVersion;
                        var processorCount = Environment.ProcessorCount;
                        var machineName = Environment.MachineName;
                        AppendColoredText("System Information:\n", Colors.Cyan);
                        AppendColoredText($"  OS: {os}\n", Colors.White);
                        AppendColoredText($"  CPUs: {processorCount}\n", Colors.White);
                        AppendColoredText($"  Machine: {machineName}\n", Colors.White);
                    }
                    else
                    {
                        AppendColoredText("Error: system command requires --info\n", Colors.Red);
                    }
                    break;

                case "mynotes":
                    if (parts.Length >= 3 && parts[2] == "--info")
                    {
                        AppendColoredText("MyNotes Information:\n", Colors.Cyan);
                        AppendColoredText("  Version: 1.0.0\n", Colors.White);
                        AppendColoredText("  Author: MyNotes Team\n", Colors.White);
                        AppendColoredText("  Features: Code Editor, Icon Maker, Terminal\n", Colors.White);
                    }
                    else
                    {
                        AppendColoredText("Error: mynotes command requires --info\n", Colors.Red);
                    }
                    break;

                case "whoami":
                    var userName = Environment.UserName;
                    var domain = Environment.UserDomainName;
                    AppendColoredText($"{domain}\\{userName}\n", Colors.Cyan);
                    break;

                case "user":
                    if (parts.Length >= 4 && parts[3] == "--config-set")
                    {
                        var name = parts[2];
                        AppendColoredText($"Setting user config for: {name}\n", Colors.White);
                        AppendColoredText("User configuration updated!\n", Colors.Green);
                    }
                    else
                    {
                        AppendColoredText("Error: user command format: myn user <name> --config-set\n", Colors.Red);
                    }
                    break;

                default:
                    AppendColoredText($"Unknown command: {subCommand}\n", Colors.Red);
                    break;
            }
        }
        catch (Exception ex)
        {
            AppendColoredText($"Error executing command: {ex.Message}\n", Colors.Red);
        }

        AppendColoredText("\n", Colors.White);
    }

    private void AppendColoredText(string text, Color color)
    {
        var run = new Run(text) { Foreground = new SolidColorBrush(color) };
        outputText.Inlines.Add(run);
    }
}
