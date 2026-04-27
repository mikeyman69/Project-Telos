using System.Collections.ObjectModel;
using Microsoft.Maui.ApplicationModel;
using Project_Telos.Data;
using Project_Telos.Models;
using Project_Telos.Pages;

namespace Project_Telos
{
    public partial class MainPage : ContentPage
    {
        readonly ObservableCollection<GoalEntryItem> projectItems = new ObservableCollection<GoalEntryItem>();
        private List<GoalEntryItem> displayItems;
        private readonly GoalItemDatabase _database;
        private double goalPercent;
        private string type;

        public MainPage()
        {
            InitializeComponent();

            // Use the shared database instance 
            _database = DatabaseService.Database;

            ProjectItemsCollectionView.ItemsSource = projectItems;

            // Load persisted items
            LoadItemsAsync();
        }

        public async void LoadItemsAsync()
        {
            var items = await _database.GetAllAsync().ConfigureAwait(false);

            MainThread.BeginInvokeOnMainThread(() =>
            {
                projectItems.Clear();
                foreach (var it in items)
                {
                    projectItems.Add(it);
                }
                int max = Preferences.Get("MaxItemCount", 5);
                var itemsToShow = items.Take(max).ToList();

                ProjectItemsCollectionView.ItemsSource = itemsToShow;
                StatusText.Text = $" ➕Loaded {itemsToShow.Count} of {items.Count}";
            });
        }

        protected override void OnAppearing()
        {
            LoadItemsAsync();
        }

        private async void OnEntryTapped(object sender, EventArgs e)
        {
            GoalEntryItem selectedItem = (GoalEntryItem)((TappedEventArgs)e).Parameter;
            await Navigation.PushAsync(new EditGoals(selectedItem));
        }

        public void Type(object sender, EventArgs e)
        {
            if (sender is RadioButton btn)
            {
                type = btn.Content.ToString();
            }
        }
        private void SortLife(object sender, EventArgs e)
        {
            var itemsfull = _database.GetAllAsync().Result;
            var sortedItems = itemsfull.Where(i => i.Type=="Lifestyle").ToList();
            ProjectItemsCollectionView.ItemsSource = sortedItems;
        }

        private void SortProject(object sender, EventArgs e)
        {
            var itemsfull = _database.GetAllAsync().Result;
            var sortedItems = itemsfull.Where(i => i.Type== "Project").ToList();
            ProjectItemsCollectionView.ItemsSource = sortedItems;
        }
        private void SortSocial(object sender, EventArgs e)
        {
            var itemsfull = _database.GetAllAsync().Result;
            var sortedItems = itemsfull.Where(i => i.Type=="Social").ToList();
            ProjectItemsCollectionView.ItemsSource = sortedItems;
        }
        private void SortCareer(object sender, EventArgs e)
        {
            var itemsfull = _database.GetAllAsync().Result;
            var sortedItems = itemsfull.Where(i => i.Type=="Career").ToList();
            ProjectItemsCollectionView.ItemsSource = sortedItems;
        }
        public async void SearchChange(object sender, TextChangedEventArgs e)
        {
            var itemsfull = await _database.GetAllAsync();
            string comparetxt = e.NewTextValue;
            int max = Preferences.Get("MaxItemCount", 5);
            if (string.IsNullOrEmpty(comparetxt))
            {
                ProjectItemsCollectionView.ItemsSource = itemsfull.Take(max).ToList();
                StatusText.Text = "➕Items Loaded";
            }
            else
            {

                GoalEntryItem[] items = itemsfull.Where(i => i.Goal.Contains(comparetxt, StringComparison.OrdinalIgnoreCase)).ToArray();
                displayItems = items.ToList();
                ProjectItemsCollectionView.ItemsSource = items.Take(max).ToArray();
                StatusText.Text = "➕Items Loaded";

                if (!items.Any())
                {
                    StatusText.Text = "−No items found. Try a different search";
                }
            }

        }

        private async void OnGoalClicked(object sender, EventArgs e)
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

            if (selectedItem is not null)
            {
                await Navigation.PushAsync(new PrevGoals(selectedItem));
            }

            var count = await _database.CountAsync().ConfigureAwait(false);
            if (count > 0)
            {
                var increment = 1.0 / count;

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    goalPercent = Math.Min(1.0, MyProgressBar.Progress + increment);
                    MyProgressBar.Progress = goalPercent;
                    percentageLabel.Text = $"{(int)(goalPercent * 100)}%";
                });
            }
        }

        // Adds a new item to the DB
        private async void OnEntryClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(GoalEntry.Text) && string.IsNullOrWhiteSpace(GoalEntryDetails.Text))
            {
                GoalEntry.Placeholder = "Please enter a goal.";
                GoalEntryDetails.Placeholder = "Please enter details.";
                return;
            }

            // Create DB model from the captured values
            var newItem = new GoalEntryItem
            {
                Goal = GoalEntry.Text,
                Details = GoalEntryDetails.Text,
                DateCreated = DateTime.UtcNow,
                Type = type
            };

            await _database.SaveAsync(newItem).ConfigureAwait(false);

            // Add to the observable collection
            MainThread.BeginInvokeOnMainThread(() =>
            {
                projectItems.Add(newItem);
                GoalEntry.Text = string.Empty;
                GoalEntryDetails.Text = string.Empty;
                _ = GoalEntry.Focus();
            });
        }
    }
}