using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShopList.Maui.Data;
using ShopList.Maui.Models;

namespace ShopList.Maui.ViewModels
{
    public partial class EditShopListItemViewModel
        : ObservableObject, IQueryAttributable
    {
        [ObservableProperty]
        private ShopListItem _item;

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("Item", out object item))
            {
                Item = (ShopListItem) item;
            }
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            await AppSQLiteDatabase.AddAsync(Item);
        }
    }
}
