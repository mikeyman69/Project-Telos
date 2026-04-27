using Project_Telos.Data;
using System.IO;
using System.Text.Json;
using Microsoft.Maui.ApplicationModel;

namespace Project_Telos.Pages;

public partial class DisplayAPI : ContentPage
{
    private readonly ApiService apiService = new ApiService();
    private JsonDocument? launchSettingsJson;

    public DisplayAPI()
    {
        InitializeComponent();
        LoadLaunchSettingsJsonAsync();
    }
 
    private async void LoadLaunchSettingsJsonAsync()
    {
        try
        {
            using var stream = await FileSystem.OpenAppPackageFileAsync("DummyFile.json");
            launchSettingsJson = await JsonDocument.ParseAsync(stream).ConfigureAwait(false);
            ApiStatus.Text = "File found";
        }
        catch (FileNotFoundException)
        {
            ApiStatus.Text = "DummyFile.json not found in app package.";
        }
        catch (Exception ex)
        {
           ApiStatus.Text = $"Error loading JSON: {ex.Message}";
        }
    }
    public async void OnFetchApiDataClicked(object sender, EventArgs e)
    {
        try
        {
            ApiStatus.Text = "Loading...";
            await Task.Yield();
            var items = await apiService.GetAsync(launchSettingsJson);
            ApiDataCollectionView.ItemsSource = items;
            ApiStatus.Text = $"Loaded {items.Count} items";
        }
        catch (Exception ex)
        {
            ApiStatus.Text = "There was an error loading data";
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }
}