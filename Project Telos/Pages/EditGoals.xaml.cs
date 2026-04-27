namespace Project_Telos.Pages;
using Microsoft.Maui.Controls;
using Project_Telos.Data;
using Project_Telos.Models;


public partial class EditGoals : ContentPage
{
    private readonly GoalItemDatabase? _database;
    public EditGoals()
	{
		InitializeComponent();
        _database = DatabaseService.Database;
    }

    public EditGoals(GoalEntryItem item) : this()
    {
        BindingContext = item;
    }

    private async void OnEntrySaved(object sender, EventArgs e)
    {

        if (string.IsNullOrWhiteSpace(NewGoalEntry.Text) && string.IsNullOrWhiteSpace(NewGoalEntryDetails.Text))
         { 
            NewGoalEntry.Placeholder = "Please enter a new goal";
            NewGoalEntryDetails.Placeholder = "Please enter goal details here";
            return;
        }
        else if (BindingContext is GoalEntryItem item) {

            item.Goal = NewGoalEntry.Text;
            item.Details = NewGoalEntryDetails.Text;
            item.DateCreated = DateTime.UtcNow;
            await _database.SaveAsync(item);
        }
        LoadItems();
    }
    private async void LoadItems()
    {
        await _database.GetAllAsync();
    }

    private async void OnEntryDeleted(object sender, EventArgs e)
    {
        if (BindingContext is GoalEntryItem item)
        {
          await _database.DeleteAsync(item);
            LoadItems();
        }
    }
}