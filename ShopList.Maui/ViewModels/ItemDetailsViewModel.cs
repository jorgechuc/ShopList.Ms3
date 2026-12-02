using CommunityToolkit.Mvvm.ComponentModel;
using ShopList.Maui.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopList.Maui.ViewModels
{
    public partial class ItemDetailsViewModel
        : ObservableObject, IQueryAttributable
    {
        [ObservableProperty]
        private ShopListItem _item;

        public Func<ShopListItem, Task> ParentRefreshAction { get; set; }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("Item", out object? item))
            {
                Item = (ShopListItem) item;
            }
            if (query.TryGetValue("ParentRefreshAction", out object? parentRefreshAction))
            {
                ParentRefreshAction = (Func<ShopListItem, Task>) parentRefreshAction;
            }
            query.Clear();
        }
    }
}
