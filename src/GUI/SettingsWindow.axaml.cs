using Avalonia.Controls;
using UtilitiesManager.ViewModels;

namespace UtilitiesManager;

public partial class SettingsWindow : Window
{
    public SettingsWindow()
    {
        InitializeComponent();
        DataContext = new SettingsViewModel
        {
            ConfirmEnterBIOSAsync = () => new ConfirmDialog(
                "Enter BIOS",
                "This will restart the computer now and open the firmware (BIOS/UEFI) setup. Unsaved work will be lost.\n\nRestart into BIOS?",
                "Restart").ShowDialog<bool>(this)
        };
    }
}
