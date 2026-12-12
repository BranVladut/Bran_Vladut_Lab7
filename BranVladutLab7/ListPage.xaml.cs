using System.Globalization;
using SQLite;
using BranVladutLab7.Data;
using BranVladutLab7.Models;

namespace BranVladutLab7;

public partial class ListPage : ContentPage, IQueryAttributable
{
    readonly ShoppingListDatabase database;

    public ListPage(ShoppingListDatabase database)
    {
        InitializeComponent();
        this.database = database;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("ShopList", out var value) && value is ShopList slist)
            BindingContext = slist;
        else
            BindingContext = new ShopList();
    }

    async void OnSaveButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        if (string.IsNullOrWhiteSpace(slist.Description))
        {
            await DisplayAlertAsync("Date incomplete",
                "Introduceți descrierea listei de cumpărături.", "OK");
            return;
        }

        // acceptă atât 12,5 cât și 12.5
        var budgetText = (budgetEntry.Text ?? "").Replace(',', '.');

        if (!decimal.TryParse(budgetText, NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out var budget) || budget <= 0)
        {
            await DisplayAlertAsync("Buget invalid",
                "Bugetul trebuie să fie un număr pozitiv.", "OK");
            return;
        }

        slist.Budget = budget;
        slist.Date = DateTime.Now;

        try
        {
            await database.SaveShopListAsync(slist);
            await Shell.Current.GoToAsync("..");
        }
        catch (SQLiteException)
        {
            await DisplayAlertAsync("Eroare",
                "Există deja o listă cu această descriere.", "OK");
        }
    }

    async void OnDeleteButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        if (slist.ID != 0)
        {
            bool confirm = await DisplayAlertAsync("Confirmare",
                $"Ștergeți lista „{slist.Description}”?", "Da", "Nu");
            if (!confirm)
                return;

            await database.DeleteShopListAsync(slist);
        }

        await Shell.Current.GoToAsync("..");
    }
}
