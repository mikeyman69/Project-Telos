using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using System;
using System.ComponentModel;
using System.Windows.Input;

namespace Project_Telos.ViewModels
{
    public class SettingsPageVM : INotifyPropertyChanged
    {
        // Singleton instance so multiple pages share the same viewmodel
        public static SettingsPageVM Instance { get; } = new SettingsPageVM();

        private const string KeyUserName = "settings_username";
        private const string KeyUserBio = "settings_userbio";
        private const string KeyUserAge = "settings_userage";
        private const string KeyIsDarkTheme = "settings_isdarktheme";
        private double _maxItemCount;
        private string _userName = string.Empty;
        private string _userBio = string.Empty;
        private string _userAge = string.Empty;
        private bool _isDarkTheme;

        // Load saved values
        private SettingsPageVM()
        {
            _userName = Preferences.Get(KeyUserName, string.Empty);
            _userBio = Preferences.Get(KeyUserBio, string.Empty);
            _userAge = Preferences.Get(KeyUserAge, string.Empty);
            _isDarkTheme = Preferences.Get(KeyIsDarkTheme, false);

            
            Application.Current.UserAppTheme = _isDarkTheme ? AppTheme.Dark : AppTheme.Light;
            ClickCommand = new Command(ResetSettingsCommand);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public ICommand ClickCommand { get; private set; }
        public string UserName
        {
            get => _userName;
            set
            {
                if (value == _userName) return;
                _userName = value;
                Preferences.Set(KeyUserName, value);
                OnPropertyChanged(nameof(UserName));
            }
        }

        public string UserBio
        {
            get => _userBio;
            set
            {
                if (value == _userBio) return;
                _userBio = value;
                Preferences.Set(KeyUserBio, value);
                OnPropertyChanged(nameof(UserBio));
            }
        }

        public string UserAge
        {
            get => _userAge;
            set
            {
                if (value == _userAge) return;
                _userAge = value;
                Preferences.Set(KeyUserAge, value);
                OnPropertyChanged(nameof(UserAge));
            }
        }

     
        public bool IsDarkTheme
        {
            get => _isDarkTheme;
            set
            {
                if (value == _isDarkTheme) return;
                _isDarkTheme = value;
                Preferences.Set(KeyIsDarkTheme, value);
                Application.Current.UserAppTheme = value ? AppTheme.Dark : AppTheme.Light;
                OnPropertyChanged(nameof(IsDarkTheme));
            }
        }
        public double MaxItemCount
        {
            get => _maxItemCount;
            set
            {
                if (Math.Abs(value - _maxItemCount) < double.Epsilon) return;
                _maxItemCount = value;

                Preferences.Set("MaxItemCount", (int)_maxItemCount);

                OnPropertyChanged(nameof(MaxItemCount));
            }
        }

        private async void ResetSettingsCommand(object obj)
        {
            Preferences.Set("MaxItemCount", 3);
            Preferences.Set("IsDarkTheme", false);
            MaxItemCount = 3;
            IsDarkTheme = false;
            await Shell.Current.DisplayAlert("Settings", "Settings have been reset to defaults.", "OK");


        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
