using System;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;

namespace UtilitiesManager.ViewModels
{
    public class MainWindowViewModel : BaseViewModel
    {
        private readonly CheckDependencyCommand _checker = new();
        private readonly ChangeValueCommand _changer = new();
        
        private int _soundLevel;
        private int _brightness;
        private string _soundLevelText = "";
        private string _brightnessText = "";
        private bool _brightnessAvailable;
        private bool _soundAvailable;
        private bool _batteryAvailable;
        private bool _wifiAvailable;
        private bool _bluetoothAvailable;

        public int SoundLevel
        {
            get => _soundLevel;
            set
            {
                if (SetProperty(ref _soundLevel, value))
                {
                    SoundLevelText = value.ToString();
                    if (_soundAvailable)
                        _changer.SetVolumeAsync(value).ConfigureAwait(false);
                }
            }
        }

        public string SoundLevelText
        {
            get => _soundLevelText;
            set
            {
                if (SetProperty(ref _soundLevelText, value))
                {
                    if (int.TryParse(value, out int newValue) && newValue >= 0 && newValue <= 100)
                    {
                        SoundLevel = newValue;
                    }
                }
            }
        }

        public int Brightness
        {
            get => _brightness;
            set
            {
                if (SetProperty(ref _brightness, value))
                {
                    BrightnessText = value.ToString();
                    if (_brightnessAvailable)
                        _changer.SetBrightnessAsync(value).ConfigureAwait(false);
                }
            }
        }

        public string BrightnessText
        {
            get => _brightnessText;
            set
            {
                if (SetProperty(ref _brightnessText, value))
                {
                    if (int.TryParse(value, out int newValue) && newValue >= 1 && newValue <= 100)
                    {
                        Brightness = newValue;
                    }
                }
            }
        }

        public bool BrightnessAvailable
        {
            get => _brightnessAvailable;
            set => SetProperty(ref _brightnessAvailable, value);
        }

        public bool SoundAvailable
        {
            get => _soundAvailable;
            set => SetProperty(ref _soundAvailable, value);
        }

        public bool WiFiAvailable
        {
            get => _wifiAvailable;
            set 
            { 
                if (SetProperty(ref _wifiAvailable, value))
                {
                    ((RelayCommand)OpenWiFiCommand).RaiseCanExecuteChanged();
                }
            }
        }

        public bool BluetoothAvailable
        {
            get => _bluetoothAvailable;
            set 
            { 
                if (SetProperty(ref _bluetoothAvailable, value))
                {
                    ((RelayCommand)OpenBluetoothCommand).RaiseCanExecuteChanged();
                }
            }
        }

        public bool BatteryAvailable
        {
            get => _batteryAvailable;
            set 
            { 
                if (SetProperty(ref _batteryAvailable, value))
                {
                    ((RelayCommand)OpenBatteryCommand).RaiseCanExecuteChanged();
                }
            }
        }

        public ICommand OpenBatteryCommand { get; }
        public ICommand OpenWiFiCommand { get; }
        public ICommand OpenBluetoothCommand { get; }
        public ICommand OpenSettingsCommand { get; }

        public MainWindowViewModel()
        {
            OpenBatteryCommand = new RelayCommand(OpenBattery, () => BatteryAvailable);
            OpenWiFiCommand = new RelayCommand(OpenWiFi, () => WiFiAvailable);
            OpenBluetoothCommand = new RelayCommand(OpenBluetooth, () => BluetoothAvailable);
            OpenSettingsCommand = new RelayCommand(OpenSettings);
            
            InitializeValues();
        }

        private void InitializeValues()
        {
            try
            {
                _checker.LoadOriginalValues();
                SoundLevel = _checker.OriginalValueSound;
                Brightness = _checker.OriginalValueLight;
                SoundLevelText = SoundLevel.ToString();
                BrightnessText = Brightness.ToString();
                
                // Test the dependency detection directly
                Console.WriteLine($"nmcli available: {_checker.IsNmcliAvailable}");
                Console.WriteLine($"WiFiAvailable set to: {_checker.IsNmcliAvailable}");
                
                BrightnessAvailable = _checker.IsBrightnessCtlAvailable;
                SoundAvailable = _checker.IsPactlAvailable;
                BatteryAvailable = _checker.IsUpowerAvailable;
                WiFiAvailable = _checker.IsNmcliAvailable;
                BluetoothAvailable = _checker.IsBluetoothctlAvailable;
                
                Console.WriteLine($"Final WiFiAvailable: {WiFiAvailable}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error initializing values: {ex.Message}");
            }
        }

        private void OpenBattery()
        {
            System.Diagnostics.Debug.WriteLine($"OpenBattery called. BatteryAvailable: {BatteryAvailable}");
            if (BatteryAvailable)
            {
                try
                {
                    var batteryWindow = new BatteryWindow();
                    // Center the window on screen since we can't set owner from ViewModel
                    batteryWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;
                    batteryWindow.Show();
                    System.Diagnostics.Debug.WriteLine("BatteryWindow created and shown successfully");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error creating BatteryWindow: {ex.Message}");
                }
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("Battery not available, window not opened");
            }
        }

        private void OpenWiFi()
        {
            System.Diagnostics.Debug.WriteLine($"OpenWiFi called. WiFiAvailable: {WiFiAvailable}");
            if (WiFiAvailable)
            {
                try
                {
                    var wifiWindow = new WiFiWindow();
                    // Center the window on screen since we can't set owner from ViewModel
                    wifiWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;
                    wifiWindow.Show();
                    System.Diagnostics.Debug.WriteLine("WiFiWindow created and shown successfully");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error creating WiFiWindow: {ex.Message}");
                }
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("WiFi not available, window not opened");
            }
        }

        private void OpenBluetooth()
        {
            System.Diagnostics.Debug.WriteLine($"OpenBluetooth called. BluetoothAvailable: {BluetoothAvailable}");
            if (BluetoothAvailable)
            {
                try
                {
                    var bluetoothWindow = new BluetoothWindow();
                    // Center the window on screen since we can't set owner from ViewModel
                    bluetoothWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;
                    bluetoothWindow.Show();
                    System.Diagnostics.Debug.WriteLine("BluetoothWindow created and shown successfully");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error creating BluetoothWindow: {ex.Message}");
                }
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("Bluetooth not available, window not opened");
            }
        }

        private void OpenSettings()
        {
            try
            {
                var settingsWindow = new SettingsWindow();
                // Get the main window to use as owner so settings appears on top
                var mainWindow = Application.Current?.ApplicationLifetime 
                    is IClassicDesktopStyleApplicationLifetime desktop 
                    ? desktop.MainWindow : null;
                // Show with owner so window appears on top of main window
                if (mainWindow != null)
                {
                    settingsWindow.Show(mainWindow);
                }
                else
                {
                    settingsWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;
                    settingsWindow.Show();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error creating SettingsWindow: {ex.Message}");
            }
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool>? _canExecute;

        public event EventHandler? CanExecuteChanged;

        public RelayCommand(Action execute, Func<bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter)
        {
            return _canExecute?.Invoke() ?? true;
        }

        public void Execute(object? parameter)
        {
            _execute();
        }

        public void RaiseCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
