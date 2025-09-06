using PhoneBookSQLite.MVVM.Pages;

namespace PhoneBookSQLite
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new Home());
        }
    }
}
