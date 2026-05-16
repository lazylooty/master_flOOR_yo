using master_floor.Views;
using Microsoft.Maui.Controls;

namespace master_floor;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        MainPage = new NavigationPage(new MainPage());

       
    }
}