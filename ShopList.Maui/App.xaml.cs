using Microsoft.Data.Sqlite;
using ShopList.Maui.Data;

namespace ShopList.Maui
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            InitializeDb();
        }

        async void InitializeDb()
        {
            await AppSQLiteDatabase.InitializeDatabaseAsync();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}