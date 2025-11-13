using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ICSharpCode.AvalonEdit.Highlighting;
using ICSharpCode.AvalonEdit.CodeCompletion;
using ICSharpCode.AvalonEdit.Editing;
using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Highlighting.Xshd;
using System.IO;
using System.Xml;
using System.Text.RegularExpressions;

namespace MyNotes;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private class CompletionData : ICompletionData
    {
        public CompletionData(string text, string description)
        {
            Text = text;
            Content = text;
            Description = description;
        }

        public System.Windows.Media.ImageSource Image { get; } = null;
        public string Text { get; }
        public object Content { get; }
        public object Description { get; }
        public double Priority { get; } = 0;

        public void Complete(TextArea textArea, ISegment completionSegment, EventArgs insertionRequestEventArgs)
        {
            textArea.Document.Replace(completionSegment, Text);
        }
    }

    public MainWindow()
    {
        InitializeComponent();
        this.Show(); // Ensure window is visible
        Loaded += MainWindow_Loaded;
    }

    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            textEditor.TextArea.TextEntered += TextArea_TextEntered;
            textEditor.TextArea.TextEntering += TextArea_TextEntering;
            textEditor.TextArea.IndentationStrategy = new ICSharpCode.AvalonEdit.Indentation.DefaultIndentationStrategy();
            textEditor.PreviewKeyDown += TextEditor_PreviewKeyDown;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error initializing editor: {ex.Message}", "Startup Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void TextArea_TextEntered(object sender, TextCompositionEventArgs e)
    {
        if (e.Text == "<" && textEditor.SyntaxHighlighting?.Name == "XML") // HTML
        {
            ShowHtmlCompletion();
        }
    }

    private void TextArea_TextEntering(object sender, TextCompositionEventArgs e)
    {
        // Auto-close brackets
        if (e.Text == "(")
        {
            textEditor.Document.Insert(textEditor.CaretOffset, ")");
            textEditor.CaretOffset--;
        }
        else if (e.Text == "[")
        {
            textEditor.Document.Insert(textEditor.CaretOffset, "]");
            textEditor.CaretOffset--;
        }
        else if (e.Text == "\"")
        {
            textEditor.Document.Insert(textEditor.CaretOffset, "\"");
            textEditor.CaretOffset--;
        }
        else if (e.Text == "'")
        {
            textEditor.Document.Insert(textEditor.CaretOffset, "'");
            textEditor.CaretOffset--;
        }
        // { is handled in PreviewKeyDown for Enter
    }

    private void TextEditor_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            var offset = textEditor.CaretOffset;
            if (offset > 0)
            {
                var prevChar = textEditor.Document.GetCharAt(offset - 1);
                if (prevChar == '{')
                {
                    // Find the indentation of the current line
                    var line = textEditor.Document.GetLineByOffset(offset);
                    var lineText = textEditor.Document.GetText(line.Offset, line.Length);
                    var currentIndent = lineText.Length - lineText.TrimStart().Length;

                    // Insert newline, indent, closing brace with same indentation
                    var indent = new string(' ', currentIndent);
                    textEditor.Document.Insert(offset, "\n" + new string(' ', currentIndent + textEditor.Options.IndentationSize) + "\n" + indent + "}");
                    textEditor.CaretOffset = offset + 1 + currentIndent + textEditor.Options.IndentationSize;
                    e.Handled = true;
                }
            }
        }
        else if (e.Key == Key.Back)
        {
            var offset = textEditor.CaretOffset;
            if (offset > 0)
            {
                var prevChar = textEditor.Document.GetCharAt(offset - 1);
                var nextChar = offset < textEditor.Document.TextLength ? textEditor.Document.GetCharAt(offset) : '\0';

                // Check for bracket pairs
                if ((prevChar == '(' && nextChar == ')') ||
                    (prevChar == '{' && nextChar == '}') ||
                    (prevChar == '[' && nextChar == ']') ||
                    (prevChar == '"' && nextChar == '"') ||
                    (prevChar == '\'' && nextChar == '\''))
                {
                    // Remove both characters
                    textEditor.Document.Remove(offset - 1, 2);
                    e.Handled = true;
                }
            }
        }
        else if (e.Key == Key.Delete)
        {
            var offset = textEditor.CaretOffset;
            if (offset < textEditor.Document.TextLength)
            {
                var currentChar = textEditor.Document.GetCharAt(offset);
                var nextChar = offset + 1 < textEditor.Document.TextLength ? textEditor.Document.GetCharAt(offset + 1) : '\0';

                // Check for bracket pairs
                if ((currentChar == '(' && nextChar == ')') ||
                    (currentChar == '{' && nextChar == '}') ||
                    (currentChar == '[' && nextChar == ']') ||
                    (currentChar == '"' && nextChar == '"') ||
                    (currentChar == '\'' && nextChar == '\''))
                {
                    // Remove both characters
                    textEditor.Document.Remove(offset, 2);
                    e.Handled = true;
                }
            }
        }
    }

    private void ShowHtmlCompletion()
    {
        var completionWindow = new CompletionWindow(textEditor.TextArea);
        var data = completionWindow.CompletionList.CompletionData;
        string[] htmlTags = { "html", "head", "body", "div", "span", "p", "a", "img", "ul", "li", "table", "tr", "td", "form", "input", "button" };
        foreach (var tag in htmlTags)
        {
            data.Add(new CompletionData(tag, tag));
        }
        completionWindow.Show();
        completionWindow.Closed += (s, e) => completionWindow = null;
    }

    // Tools menu
    private void LanguageSelector_Click(object sender, RoutedEventArgs e)
    {
        var menuItem = sender as MenuItem;
        if (menuItem == null) return;
        var language = menuItem.Header.ToString();

        switch (language)
        {
            case "C#":
                textEditor.SyntaxHighlighting = HighlightingManager.Instance.GetDefinition("C#");
                textEditor.Foreground = Brushes.White;
                break;
            case "Ruby":
                textEditor.SyntaxHighlighting = HighlightingManager.Instance.GetDefinition("Ruby");
                textEditor.Foreground = Brushes.White;
                break;
            case "JavaScript":
                textEditor.SyntaxHighlighting = HighlightingManager.Instance.GetDefinition("JavaScript");
                textEditor.Foreground = Brushes.White;
                break;
            case "HTML":
                textEditor.SyntaxHighlighting = HighlightingManager.Instance.GetDefinition("XML");
                textEditor.Foreground = Brushes.White;
                break;
            case "CSS":
                textEditor.SyntaxHighlighting = HighlightingManager.Instance.GetDefinition("CSS");
                textEditor.Foreground = Brushes.White;
                break;
            case "Python":
                textEditor.SyntaxHighlighting = HighlightingManager.Instance.GetDefinition("Python");
                textEditor.Foreground = Brushes.White;
                break;
            case "C":
                textEditor.SyntaxHighlighting = HighlightingManager.Instance.GetDefinition("C++");
                textEditor.Foreground = Brushes.White;
                break;
            case "C++":
                textEditor.SyntaxHighlighting = HighlightingManager.Instance.GetDefinition("C++");
                textEditor.Foreground = Brushes.White;
                break;
            case "Java":
                textEditor.SyntaxHighlighting = HighlightingManager.Instance.GetDefinition("Java");
                textEditor.Foreground = Brushes.White;
                break;
            case "MyNotesLang":
                textEditor.Foreground = new SolidColorBrush(Color.FromRgb(255, 165, 0)); // Orange for normal text
                textEditor.SyntaxHighlighting = null; // Custom highlighting not fully implemented, basic color only
                break;
            default:
                textEditor.SyntaxHighlighting = null; // Plain text
                textEditor.Foreground = Brushes.White;
                break;
        }
    }

    private void IconMaker_Click(object sender, RoutedEventArgs e)
    {
        var iconMakerWindow = new IconMakerWindow();
        iconMakerWindow.Show();
    }

    private void FileOpener_Click(object sender, RoutedEventArgs e)
    {
        var openFileDialog = new Microsoft.Win32.OpenFileDialog
        {
            Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*",
            Title = "Open File"
        };
        if (openFileDialog.ShowDialog() == true)
        {
            try
            {
                var content = System.IO.File.ReadAllText(openFileDialog.FileName);
                textEditor.Text = content;
                MessageBox.Show("File opened successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening file: {ex.Message}");
            }
        }
    }

    private void Tutorials_Click(object sender, RoutedEventArgs e)
    {
        var tutorialsWindow = new TutorialsWindow();
        tutorialsWindow.Show();
    }

    // Project menu
    private void Info_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Project Info: MyNotes v1.0");
    }

    private void OpenProject_Click(object sender, RoutedEventArgs e)
    {
        var folderDialog = new System.Windows.Forms.FolderBrowserDialog
        {
            Description = "Select Project Directory"
        };
        if (folderDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
        {
            MessageBox.Show($"Project opened from: {folderDialog.SelectedPath}");
            // Could load project files here
        }
    }

    private void SaveProject_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Save Project functionality not implemented yet.");
    }

    private void SaveToPath_Click(object sender, RoutedEventArgs e)
    {
        var saveFileDialog = new Microsoft.Win32.SaveFileDialog
        {
            Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*",
            Title = "Save to Path"
        };
        if (saveFileDialog.ShowDialog() == true)
        {
            try
            {
                System.IO.File.WriteAllText(saveFileDialog.FileName, textEditor.Text);
                MessageBox.Show("Content saved to path successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving file: {ex.Message}");
            }
        }
    }

    private void PlaceInput_Click(object sender, RoutedEventArgs e)
    {
        var inputDialog = new System.Windows.Forms.Form();
        var textBox = new System.Windows.Forms.TextBox { Left = 10, Top = 10, Width = 200 };
        var okButton = new System.Windows.Forms.Button { Text = "OK", Left = 10, Top = 40, DialogResult = System.Windows.Forms.DialogResult.OK };
        var cancelButton = new System.Windows.Forms.Button { Text = "Cancel", Left = 100, Top = 40, DialogResult = System.Windows.Forms.DialogResult.Cancel };

        inputDialog.Text = "Enter Text to Place";
        inputDialog.Controls.Add(textBox);
        inputDialog.Controls.Add(okButton);
        inputDialog.Controls.Add(cancelButton);
        inputDialog.AcceptButton = okButton;
        inputDialog.CancelButton = cancelButton;

        if (inputDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
        {
            var textToInsert = textBox.Text;
            var caretIndex = textEditor.CaretOffset;
            textEditor.Document.Insert(caretIndex, textToInsert);
        }
    }

    // Current menu
    private void SystemLoad_Click(object sender, RoutedEventArgs e)
    {
        var load = System.Environment.ProcessorCount + " CPUs";
        MessageBox.Show($"System Load: {load}");
    }

    private void AppVersion_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("App Version: 1.0.0");
    }

    private void Logs_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Logs: No logs available.");
    }

    // Configure menu
    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        var settingsDialog = new System.Windows.Forms.Form();
        settingsDialog.BackColor = System.Drawing.Color.FromArgb(45, 45, 45);
        settingsDialog.ForeColor = System.Drawing.Color.White;

        var fontSizeLabel = new System.Windows.Forms.Label { Text = "Font Size:", Left = 10, Top = 10, ForeColor = System.Drawing.Color.White };
        var fontSizeBox = new System.Windows.Forms.ComboBox { Left = 80, Top = 10, DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList };
        fontSizeBox.Items.AddRange(new string[] { "8", "10", "12", "14", "16", "18", "20", "22", "24" });
        fontSizeBox.SelectedItem = textEditor.FontSize.ToString();

        var tabSizeLabel = new System.Windows.Forms.Label { Text = "Tab Size:", Left = 10, Top = 40, ForeColor = System.Drawing.Color.White };
        var tabSizeBox = new System.Windows.Forms.ComboBox { Left = 80, Top = 40, DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList };
        tabSizeBox.Items.AddRange(new string[] { "2", "4", "6", "8" });
        tabSizeBox.SelectedItem = "4";

        var autoSaveCheck = new System.Windows.Forms.CheckBox { Text = "Auto Save", Left = 10, Top = 70, ForeColor = System.Drawing.Color.White };
        var okButton = new System.Windows.Forms.Button { Text = "OK", Left = 10, Top = 100, DialogResult = System.Windows.Forms.DialogResult.OK, BackColor = System.Drawing.Color.FromArgb(60, 60, 60), ForeColor = System.Drawing.Color.White };

        settingsDialog.Text = "Settings";
        settingsDialog.Controls.Add(fontSizeLabel);
        settingsDialog.Controls.Add(fontSizeBox);
        settingsDialog.Controls.Add(tabSizeLabel);
        settingsDialog.Controls.Add(tabSizeBox);
        settingsDialog.Controls.Add(autoSaveCheck);
        settingsDialog.Controls.Add(okButton);
        settingsDialog.AcceptButton = okButton;

        if (settingsDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
        {
            textEditor.FontSize = double.Parse(fontSizeBox.SelectedItem.ToString());
            textEditor.Options.IndentationSize = int.Parse(tabSizeBox.SelectedItem.ToString());
            // Force refresh
            textEditor.InvalidateVisual();
            MessageBox.Show($"Settings saved! Font Size: {fontSizeBox.SelectedItem}, Tab Size: {tabSizeBox.SelectedItem}");
        }
    }

    private void Looks_Click(object sender, RoutedEventArgs e)
    {
        var looksDialog = new System.Windows.Forms.Form();
        var themeLabel = new System.Windows.Forms.Label { Text = "Theme:", Left = 10, Top = 10 };
        var themeBox = new System.Windows.Forms.ComboBox { Left = 60, Top = 10 };
        themeBox.Items.AddRange(new string[] { "Dark", "Light" });
        themeBox.SelectedIndex = 0;
        var okButton = new System.Windows.Forms.Button { Text = "OK", Left = 10, Top = 40, DialogResult = System.Windows.Forms.DialogResult.OK };

        looksDialog.Text = "Looks";
        looksDialog.Controls.Add(themeLabel);
        looksDialog.Controls.Add(themeBox);
        looksDialog.Controls.Add(okButton);
        looksDialog.AcceptButton = okButton;

        if (looksDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
        {
            if (themeBox.SelectedItem.ToString() == "Light")
            {
                textEditor.Background = Brushes.White;
                textEditor.Foreground = Brushes.Black;
            }
            else
            {
                textEditor.Background = new SolidColorBrush(Color.FromRgb(30, 30, 30));
                textEditor.Foreground = Brushes.White;
            }
            MessageBox.Show("Looks updated!");
        }
    }

    private void EditorConfigs_Click(object sender, RoutedEventArgs e)
    {
        var configDialog = new System.Windows.Forms.Form();
        var wordWrapCheck = new System.Windows.Forms.CheckBox { Text = "Word Wrap", Left = 10, Top = 10, Checked = textEditor.WordWrap };
        var showLineNumbersCheck = new System.Windows.Forms.CheckBox { Text = "Show Line Numbers", Left = 10, Top = 30 };
        var okButton = new System.Windows.Forms.Button { Text = "OK", Left = 10, Top = 60, DialogResult = System.Windows.Forms.DialogResult.OK };

        configDialog.Text = "Editor Configs";
        configDialog.Controls.Add(wordWrapCheck);
        configDialog.Controls.Add(showLineNumbersCheck);
        configDialog.Controls.Add(okButton);
        configDialog.AcceptButton = okButton;

        if (configDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
        {
            textEditor.WordWrap = wordWrapCheck.Checked;
            textEditor.ShowLineNumbers = showLineNumbersCheck.Checked;
            MessageBox.Show("Editor configs updated!");
        }
    }

    private void EditorFiles_Click(object sender, RoutedEventArgs e)
    {
        var filesDialog = new System.Windows.Forms.Form();
        var filesList = new System.Windows.Forms.ListBox { Left = 10, Top = 10, Width = 200, Height = 100 };
        filesList.Items.Add("Recent files would be listed here");
        var clearButton = new System.Windows.Forms.Button { Text = "Clear Recent", Left = 10, Top = 120 };
        var okButton = new System.Windows.Forms.Button { Text = "OK", Left = 100, Top = 120, DialogResult = System.Windows.Forms.DialogResult.OK };

        filesDialog.Text = "Editor Files";
        filesDialog.Controls.Add(filesList);
        filesDialog.Controls.Add(clearButton);
        filesDialog.Controls.Add(okButton);
        filesDialog.AcceptButton = okButton;

        clearButton.Click += (s, args) => { filesList.Items.Clear(); filesList.Items.Add("Recent files cleared"); };

        filesDialog.ShowDialog();
    }

    // Build menu
    private void BuildWith_Click(object sender, RoutedEventArgs e)
    {
        var buildDialog = new System.Windows.Forms.Form();
        var compilerLabel = new System.Windows.Forms.Label { Text = "Build With:", Left = 10, Top = 10 };
        var compilerBox = new System.Windows.Forms.ComboBox { Left = 80, Top = 10, DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList };
        compilerBox.Items.AddRange(new string[] { "C# Compiler", "Python Interpreter", "Java Compiler", "GCC", "Node.js" });
        compilerBox.SelectedIndex = 0;
        var buildButton = new System.Windows.Forms.Button { Text = "Build & Run", Left = 10, Top = 40, DialogResult = System.Windows.Forms.DialogResult.OK };

        buildDialog.Text = "Build With";
        buildDialog.Controls.Add(compilerLabel);
        buildDialog.Controls.Add(compilerBox);
        buildDialog.Controls.Add(buildButton);
        buildDialog.AcceptButton = buildButton;

        if (buildDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
        {
            var tempFile = System.IO.Path.GetTempFileName();
            var selectedCompiler = compilerBox.SelectedItem.ToString();
            string output = "";

            try
            {
                switch (selectedCompiler)
                {
                    case "C# Compiler":
                        System.IO.File.WriteAllText(tempFile + ".cs", textEditor.Text);
                        var csProcess = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = "dotnet",
                            Arguments = $"run \"{tempFile}.cs\"",
                            UseShellExecute = false,
                            RedirectStandardOutput = true,
                            RedirectStandardError = true,
                            CreateNoWindow = true
                        });
                        csProcess.WaitForExit();
                        output = csProcess.StandardOutput.ReadToEnd() + csProcess.StandardError.ReadToEnd();
                        break;

                    case "Python Interpreter":
                        System.IO.File.WriteAllText(tempFile + ".py", textEditor.Text);
                        var pyProcess = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = "python",
                            Arguments = $"\"{tempFile}.py\"",
                            UseShellExecute = false,
                            RedirectStandardOutput = true,
                            RedirectStandardError = true,
                            CreateNoWindow = true
                        });
                        pyProcess.WaitForExit();
                        output = pyProcess.StandardOutput.ReadToEnd() + pyProcess.StandardError.ReadToEnd();
                        break;

                    case "Java Compiler":
                        System.IO.File.WriteAllText(tempFile + ".java", textEditor.Text);
                        var javaProcess = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = "javac",
                            Arguments = $"\"{tempFile}.java\"",
                            UseShellExecute = false,
                            RedirectStandardOutput = true,
                            RedirectStandardError = true,
                            CreateNoWindow = true
                        });
                        javaProcess.WaitForExit();
                        if (javaProcess.ExitCode == 0)
                        {
                            var runProcess = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                            {
                                FileName = "java",
                                Arguments = System.IO.Path.GetFileNameWithoutExtension(tempFile),
                                UseShellExecute = false,
                                RedirectStandardOutput = true,
                                RedirectStandardError = true,
                                CreateNoWindow = true
                            });
                            runProcess.WaitForExit();
                            output = runProcess.StandardOutput.ReadToEnd() + runProcess.StandardError.ReadToEnd();
                        }
                        else
                        {
                            output = javaProcess.StandardOutput.ReadToEnd() + javaProcess.StandardError.ReadToEnd();
                        }
                        break;

                    case "GCC":
                        System.IO.File.WriteAllText(tempFile + ".c", textEditor.Text);
                        var gccProcess = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = "gcc",
                            Arguments = $"\"{tempFile}.c\" -o \"{tempFile}.exe\"",
                            UseShellExecute = false,
                            RedirectStandardOutput = true,
                            RedirectStandardError = true,
                            CreateNoWindow = true
                        });
                        gccProcess.WaitForExit();
                        if (gccProcess.ExitCode == 0)
                        {
                            var runGcc = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                            {
                                FileName = tempFile + ".exe",
                                UseShellExecute = false,
                                RedirectStandardOutput = true,
                                RedirectStandardError = true,
                                CreateNoWindow = true
                            });
                            runGcc.WaitForExit();
                            output = runGcc.StandardOutput.ReadToEnd() + runGcc.StandardError.ReadToEnd();
                        }
                        else
                        {
                            output = gccProcess.StandardOutput.ReadToEnd() + gccProcess.StandardError.ReadToEnd();
                        }
                        break;

                    case "Node.js":
                        System.IO.File.WriteAllText(tempFile + ".js", textEditor.Text);
                        var nodeProcess = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = "node",
                            Arguments = $"\"{tempFile}.js\"",
                            UseShellExecute = false,
                            RedirectStandardOutput = true,
                            RedirectStandardError = true,
                            CreateNoWindow = true
                        });
                        nodeProcess.WaitForExit();
                        output = nodeProcess.StandardOutput.ReadToEnd() + nodeProcess.StandardError.ReadToEnd();
                        break;
                }

                MessageBox.Show($"Build & Run with {selectedCompiler}:\n{output}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}\nMake sure the selected compiler is installed and in PATH.");
            }
            finally
            {
                // Clean up temp files
                try { System.IO.File.Delete(tempFile); } catch { }
                try { System.IO.File.Delete(tempFile + ".cs"); } catch { }
                try { System.IO.File.Delete(tempFile + ".py"); } catch { }
                try { System.IO.File.Delete(tempFile + ".java"); } catch { }
                try { System.IO.File.Delete(tempFile + ".class"); } catch { }
                try { System.IO.File.Delete(tempFile + ".c"); } catch { }
                try { System.IO.File.Delete(tempFile + ".exe"); } catch { }
                try { System.IO.File.Delete(tempFile + ".js"); } catch { }
            }
        }
    }

    private void BuildMyNoteB_Click(object sender, RoutedEventArgs e)
    {
        var result = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
        {
            FileName = "dotnet",
            Arguments = "build MyNotes.csproj",
            UseShellExecute = false,
            RedirectStandardOutput = true,
            CreateNoWindow = true
        });

        result.WaitForExit();
        var output = result.StandardOutput.ReadToEnd();
        MessageBox.Show($"Build MyNotes:\n{output}");
    }

    private void AwaitInput_Click(object sender, RoutedEventArgs e)
    {
        var inputDialog = new System.Windows.Forms.Form();
        var promptLabel = new System.Windows.Forms.Label { Text = "Enter input:", Left = 10, Top = 10 };
        var inputBox = new System.Windows.Forms.TextBox { Left = 10, Top = 30, Width = 200 };
        var okButton = new System.Windows.Forms.Button { Text = "Submit", Left = 10, Top = 60, DialogResult = System.Windows.Forms.DialogResult.OK };

        inputDialog.Text = "Await Input";
        inputDialog.Controls.Add(promptLabel);
        inputDialog.Controls.Add(inputBox);
        inputDialog.Controls.Add(okButton);
        inputDialog.AcceptButton = okButton;

        if (inputDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
        {
            var userInput = inputBox.Text;
            textEditor.Document.Insert(textEditor.CaretOffset, $"\n// User input: {userInput}\n");
            MessageBox.Show($"Input received: {userInput}");
        }
    }

    // Terminal menu
    private void PowerShell_Click(object sender, RoutedEventArgs e)
    {
        System.Diagnostics.Process.Start("powershell.exe");
    }

    private void CommandPrompt_Click(object sender, RoutedEventArgs e)
    {
        System.Diagnostics.Process.Start("cmd.exe");
    }

    private void OpenCustomFrom_Click(object sender, RoutedEventArgs e)
    {
        var customDialog = new System.Windows.Forms.Form();
        var pathLabel = new System.Windows.Forms.Label { Text = "Terminal Path:", Left = 10, Top = 10 };
        var pathBox = new System.Windows.Forms.TextBox { Left = 10, Top = 30, Width = 250, Text = "cmd.exe" };
        var okButton = new System.Windows.Forms.Button { Text = "Open", Left = 10, Top = 60, DialogResult = System.Windows.Forms.DialogResult.OK };

        customDialog.Text = "Open Custom Terminal";
        customDialog.Controls.Add(pathLabel);
        customDialog.Controls.Add(pathBox);
        customDialog.Controls.Add(okButton);
        customDialog.AcceptButton = okButton;

        if (customDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
        {
            try
            {
                System.Diagnostics.Process.Start(pathBox.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening terminal: {ex.Message}");
            }
        }
    }

    private void MyNotesTerminal_Click(object sender, RoutedEventArgs e)
    {
        var terminalWindow = new MyNotesTerminalWindow();
        terminalWindow.Show();
    }

    private void LinuxTerminal_Click(object sender, RoutedEventArgs e)
    {
        // Try common Linux terminals
        string[] terminals = { "gnome-terminal", "konsole", "xterm", "terminator" };
        foreach (var terminal in terminals)
        {
            try
            {
                System.Diagnostics.Process.Start(terminal);
                return;
            }
            catch { }
        }
        MessageBox.Show("No Linux terminal found. Please install a terminal emulator.");
    }
}
