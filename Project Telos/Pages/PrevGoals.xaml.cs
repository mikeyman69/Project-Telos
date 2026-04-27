using System.Collections.ObjectModel;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Maui.ApplicationModel;
using Project_Telos.Data;
using Project_Telos.Models;
using Project_Telos.ViewModels;

namespace Project_Telos;

public partial class PrevGoals : ContentPage
{
    readonly ObservableCollection<GoalEntryItem> prevGoals = new ObservableCollection<GoalEntryItem>();
    private readonly PrevGoalItemDatabase _database;

    public PrevGoals()
    {
        InitializeComponent();

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "prevgoals.db3");
        _database = new PrevGoalItemDatabase(dbPath);
        int max = Preferences.Get("MaxItemCount", 3);
        PrevGoalView.ItemsSource = prevGoals;

        // Load persisted items
        LoadItemsAsync();
    }

    public PrevGoals(GoalEntryItem item) : this()
    {
        BindingContext = item;
        if (item is not null)
        {
             addItem(item);
        }
    }

    private async void addItem(GoalEntryItem item)
    {
        if (item is null) return;

        var toSave = new GoalEntryItem
        {
            Goal = item.Goal,
            Details = item.Details,
            DateCreated = item.DateCreated,
            DateCompleted = DateTime.UtcNow
        };

        await _database.SaveAsync(toSave).ConfigureAwait(false);
        LoadItemsAsync();
    }
    private async void OnGoalDelete(object sender, EventArgs e)
    {
        GoalEntryItem? selectedItem = null;

        if (sender is Button btn)
        {
            if (btn.CommandParameter is GoalEntryItem paramItem)
            {
                selectedItem = paramItem;
            }
            else if (btn.BindingContext is GoalEntryItem bcItem)
            {
                selectedItem = bcItem;
            }
        }

        if (selectedItem is null)
        {
            return;
        }
         await _database.DeleteAsync(selectedItem);
         LoadItemsAsync();
    }
    public async void LoadItemsAsync()
    {
        var items = await _database.GetAllAsync().ConfigureAwait(false);

        MainThread.BeginInvokeOnMainThread(() =>
        {
            prevGoals.Clear();
            foreach (var it in items)
            {
                prevGoals.Add(it);
            }
        });
    }

    protected override void OnAppearing()
    {
        LoadItemsAsync();
    }

}