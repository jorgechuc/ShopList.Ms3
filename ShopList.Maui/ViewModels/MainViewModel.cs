using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShopList.Maui.Data;
using ShopList.Maui.Models;
using ShopList.Maui.Views;
using System.Collections.ObjectModel;

namespace ShopList.Maui.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<ShopListItem> _items;

        public MainViewModel()
        {
            LoadItemsAsync();
        }

        private async Task LoadItemsAsync()
        {
            var allItems = await AppSQLiteDatabase.GetAllAsync();
            Items = new ObservableCollection<ShopListItem>(allItems);
        }

        [RelayCommand]
        private async Task ShowNewItemFormAsync()
        {
            await Shell.Current.GoToAsync(nameof(EditShopListItemPage));
        }
    }
}
