using System.Windows.Controls;

namespace SetupManager;

public partial class FinishPage : Page
{
    public bool ShouldLaunchMyNotes => launchCheckBox.IsChecked == true;

    public FinishPage()
    {
        InitializeComponent();
    }
}
