
namespace LanManager.Client.Views;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
	}

    private void eventsBtn_Clicked(object sender, EventArgs e)
    {
		Shell.Current.GoToAsync("///EventPage");
    }
}