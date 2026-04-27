namespace Project_Telos;
using Project_Telos.ViewModels;

public partial class HomePage: ContentPage
{
	public HomePage()
	{
        InitializeComponent();
        BindingContext = SettingsPageVM.Instance;
	}

	public void OnNavigateToMainPageClicked(object sender, EventArgs e)
	{
		Navigation.PushAsync(new MainPage());
    }
    public void NavtoPrevGoals(object sender, EventArgs e)
    {
        Navigation.PushAsync(new PrevGoals());
    }
    public void NavtoSettings(object sender, EventArgs e)
    {
        Navigation.PushAsync(new SettingsPage());
    }
    public void NavtoCalender(object sender, EventArgs e)
    {
        Navigation.PushAsync(new Pages.DisplayAPI());
    }
}
