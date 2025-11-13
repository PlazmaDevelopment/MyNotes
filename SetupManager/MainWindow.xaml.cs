using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace SetupManager;

public partial class MainWindow : Window
{
    private int currentPageIndex = 0;
    private Page[] pages;
    private LicensePage licensePage;
    private PathPage pathPage;
    private DownloadPage downloadPage;
    private FinishPage finishPage;

    public MainWindow()
    {
        InitializeComponent();

        // Initialize pages
        licensePage = new LicensePage();
        pathPage = new PathPage();
        downloadPage = new DownloadPage("");
        finishPage = new FinishPage();

        pages = new Page[] { licensePage, pathPage, downloadPage, finishPage };

        // Start with first page
        contentFrame.Navigate(licensePage);
        UpdateNavigationButtons();
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        if (currentPageIndex > 0)
        {
            currentPageIndex--;
            contentFrame.Navigate(pages[currentPageIndex]);
            UpdateNavigationButtons();
        }
    }

    private async void NextButton_Click(object sender, RoutedEventArgs e)
    {
        if (currentPageIndex == 0) // License page
        {
            if (!licensePage.acceptCheckBox.IsChecked == true)
            {
                MessageBox.Show("You must accept the license agreement to continue.", "License Agreement", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
        }

        if (currentPageIndex == 1) // Path page - prepare for installation
        {
            downloadPage = new DownloadPage(pathPage.SelectedPath);
        }

        if (currentPageIndex == 2) // Download page - start installation
        {
            nextButton.IsEnabled = false;
            backButton.IsEnabled = false;
            await downloadPage.StartInstallationAsync();
            nextButton.IsEnabled = true;
            backButton.IsEnabled = true;
        }

        if (currentPageIndex < pages.Length - 1)
        {
            currentPageIndex++;
            contentFrame.Navigate(pages[currentPageIndex]);
            UpdateNavigationButtons();
        }
        else
        {
            // Finish - close setup and optionally launch MyNotes
            if (finishPage.ShouldLaunchMyNotes)
            {
                try
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = System.IO.Path.Combine(pathPage.SelectedPath, "MyNotes.exe"),
                        UseShellExecute = true
                    });
                }
                catch
                {
                    // Ignore if MyNotes.exe doesn't exist yet (simulated installation)
                }
            }
            Close();
        }
    }

    private void UpdateNavigationButtons()
    {
        backButton.IsEnabled = currentPageIndex > 0;

        if (currentPageIndex == pages.Length - 1) // Last page
        {
            nextButton.Content = "Finish";
        }
        else if (currentPageIndex == 2) // Download page
        {
            nextButton.Content = "Install";
        }
        else
        {
            nextButton.Content = "Next";
        }
    }
}
