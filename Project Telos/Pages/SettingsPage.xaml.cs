namespace Project_Telos;
using Project_Telos.ViewModels;

public partial class SettingsPage : ContentPage
{
	public SettingsPage()
	{
		InitializeComponent();
		BindingContext = SettingsPageVM.Instance;
	}
}