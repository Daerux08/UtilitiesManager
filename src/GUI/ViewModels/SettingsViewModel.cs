using System;
using System.Threading.Tasks;
using System.Windows.Input;

namespace UtilitiesManager.ViewModels
{
	public class SettingsViewModel : BaseViewModel
	{
		private readonly EnterBIOSCommand _enterBIOSCommand = new();

		public ICommand EnterBIOSCommand { get; }

		/// <summary>
		/// Asks the user to confirm the firmware-setup reboot. Set by the view.
		/// When unset, the reboot never runs.
		/// </summary>
		public Func<Task<bool>>? ConfirmEnterBIOSAsync { get; set; }

		public SettingsViewModel()
		{
			EnterBIOSCommand = new RelayCommand(async () => await EnterBIOSAsync());
		}

		private async Task EnterBIOSAsync()
		{
			if (ConfirmEnterBIOSAsync == null || !await ConfirmEnterBIOSAsync())
				return;

			await _enterBIOSCommand.EnterBIOSAsync();
		}
	}
}
