using System.Collections.ObjectModel;
using System.Text.Json;
using Api.Models;
using Api.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Api.ViewModels
{
    public partial class UniPageViewModel : ObservableObject
    {
        private readonly HttpUniService _service;

        public ObservableCollection<UniModel> Universities { get; } = new();

        [ObservableProperty] private string _searchText = string.Empty;
        [ObservableProperty] private string _statusMessage = "Type a country, for example Algeria.";
        [ObservableProperty] private bool _isDark;

        public UniPageViewModel(HttpUniService service) => _service = service;

        // The view model controls the app theme: the Switch in the view is bound to IsDark.
        partial void OnIsDarkChanged(bool value)
        {
            if (Application.Current is not null)
                Application.Current.UserAppTheme = value ? AppTheme.Dark : AppTheme.Light;
        }

        [RelayCommand]
        private async Task Search()
        {
            string country = SearchText.Trim();
            if (country.Length == 0)
            {
                StatusMessage = "Type a country first.";
                return;
            }

            StatusMessage = "Searching…";
            Universities.Clear();

            try
            {
                var list = await _service.GetUniversitiesAsync(country);
                foreach (var uni in list) Universities.Add(uni);

                StatusMessage = list.Count == 0
                    ? $"No universities found for “{country}”."
                    : $"{list.Count} universities found.";
            }
            catch (HttpRequestException)
            {
                StatusMessage = "Can't reach the server. Check your internet connection.";
            }
            catch (TaskCanceledException)
            {
                StatusMessage = "The server took too long. Try again.";
            }
            catch (JsonException)
            {
                StatusMessage = "The server sent data in an unexpected format.";
            }
        }

        [RelayCommand]
        private async Task OpenWebsite(UniModel? uni)
        {
            if (uni is null) return;
            if (Uri.TryCreate(uni.FirstWebPage, UriKind.Absolute, out var uri))
                await Launcher.Default.OpenAsync(uri);
        }
    }
}