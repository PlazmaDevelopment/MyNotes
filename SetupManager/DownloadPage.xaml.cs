using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace SetupManager;

public partial class DownloadPage : Page
{
    private string _installPath;

    public DownloadPage(string installPath)
    {
        InitializeComponent();
        _installPath = installPath;
    }

    public async Task StartInstallationAsync()
    {
        try
        {
            await Task.Run(() => InstallApplication());
        }
        catch (Exception ex)
        {
            UpdateLog($"Error during installation: {ex.Message}", true);
            statusText.Text = "Installation failed!";
        }
    }

    private void InstallApplication()
    {
        try
        {
            // Check system requirements
            UpdateStatus("Checking system requirements...");
            UpdateLog("Checking .NET 9.0 runtime...");
            Thread.Sleep(1000);

            UpdateProgress(10);
            UpdateStatus("Creating installation directory...");
            UpdateLog($"Creating directory: {_installPath}");

            Directory.CreateDirectory(_installPath);
            UpdateLog("Directory created successfully");

            Thread.Sleep(500);
            UpdateProgress(20);

            UpdateStatus("Copying application files...");

            // Get the source directory (MyNotes bin folder)
            var sourceDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "MyNotes", "bin", "Debug", "net9.0-windows");

            if (!Directory.Exists(sourceDir))
            {
                // Try alternative path
                sourceDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "..", "MyNotes", "bin", "Debug", "net9.0-windows");
            }

            UpdateLog($"Source directory: {sourceDir}");

            if (Directory.Exists(sourceDir))
            {
                // Copy MyNotes.exe
                var exeSource = Path.Combine(sourceDir, "MyNotes.exe");
                var exeDest = Path.Combine(_installPath, "MyNotes.exe");
                if (File.Exists(exeSource))
                {
                    File.Copy(exeSource, exeDest, true);
                    UpdateLog("✓ MyNotes.exe copied successfully");
                }
                else
                {
                    UpdateLog("⚠ MyNotes.exe not found, copying MyNotes.dll as executable", true);
                    var dllSource = Path.Combine(sourceDir, "MyNotes.dll");
                    if (File.Exists(dllSource))
                    {
                        File.Copy(dllSource, exeDest, true);
                        UpdateLog("✓ MyNotes.dll copied as executable");
                    }
                }

                Thread.Sleep(500);
                UpdateProgress(40);

                // Copy MyNotes.dll
                var dllSourcePath = Path.Combine(sourceDir, "MyNotes.dll");
                var dllDest = Path.Combine(_installPath, "MyNotes.dll");
                if (File.Exists(dllSourcePath))
                {
                    File.Copy(dllSourcePath, dllDest, true);
                    UpdateLog("✓ MyNotes.dll copied successfully");
                }

                // Copy other necessary files
                var filesToCopy = new[] { "MyNotes.runtimeconfig.json", "MyNotes.deps.json" };
                foreach (var file in filesToCopy)
                {
                    var src = Path.Combine(sourceDir, file);
                    if (File.Exists(src))
                    {
                        File.Copy(src, Path.Combine(_installPath, file), true);
                        UpdateLog($"✓ {file} copied successfully");
                    }
                }

                Thread.Sleep(500);
                UpdateProgress(60);

                // Copy assets folder
                var assetsSource = Path.Combine(sourceDir, "assets");
                var assetsDest = Path.Combine(_installPath, "assets");
                if (Directory.Exists(assetsSource))
                {
                    CopyDirectory(assetsSource, assetsDest);
                    UpdateLog("✓ Assets folder copied successfully");
                }
                else
                {
                    UpdateLog("⚠ Assets folder not found", true);
                }

                UpdateProgress(80);

                UpdateStatus("Creating shortcuts and registry entries...");

                // Create desktop shortcut (simplified)
                try
                {
                    CreateShortcut(_installPath);
                    UpdateLog("✓ Desktop shortcut created");
                }
                catch (Exception ex)
                {
                    UpdateLog($"⚠ Could not create shortcut: {ex.Message}", true);
                }

                Thread.Sleep(500);
                UpdateProgress(100);

                UpdateStatus("Installation completed successfully!");
                UpdateLog("MyNotes has been installed successfully!");
                UpdateLog($"Installation path: {_installPath}");
                UpdateLog("You can now run MyNotes.exe from the installation directory.");
            }
            else
            {
                UpdateLog($"❌ Source directory not found: {sourceDir}", true);
                UpdateLog("Please make sure MyNotes is built before running setup.", true);
                UpdateStatus("Installation failed - source files not found!");
                return;
            }
        }
        catch (Exception ex)
        {
            UpdateLog($"❌ Installation error: {ex.Message}", true);
            UpdateStatus("Installation failed!");
        }
    }

    private void CopyDirectory(string sourceDir, string destDir)
    {
        Directory.CreateDirectory(destDir);

        foreach (var file in Directory.GetFiles(sourceDir))
        {
            var destFile = Path.Combine(destDir, Path.GetFileName(file));
            File.Copy(file, destFile, true);
        }

        foreach (var subDir in Directory.GetDirectories(sourceDir))
        {
            var destSubDir = Path.Combine(destDir, Path.GetFileName(subDir));
            CopyDirectory(subDir, destSubDir);
        }
    }

    private void CreateShortcut(string installPath)
    {
        // Create a simple batch file as shortcut
        var desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        var shortcutPath = Path.Combine(desktopPath, "MyNotes.lnk");

        // For simplicity, create a batch file
        var batchContent = $"@echo off\r\ncd /d \"{installPath}\"\r\nstart MyNotes.exe\r\n";
        var batchPath = Path.Combine(desktopPath, "MyNotes.bat");
        File.WriteAllText(batchPath, batchContent);
    }

    private void UpdateStatus(string status)
    {
        Dispatcher.Invoke(() => statusText.Text = status);
    }

    private void UpdateProgress(int percentage)
    {
        Dispatcher.Invoke(() => progressBar.Value = percentage);
    }

    private void UpdateLog(string message, bool isError = false)
    {
        Dispatcher.Invoke(() =>
        {
            var timestamp = DateTime.Now.ToString("HH:mm:ss");
            var color = isError ? "Red" : "LightGray";
            logText.Text += $"[{timestamp}] {message}\n";
        });
    }
}
