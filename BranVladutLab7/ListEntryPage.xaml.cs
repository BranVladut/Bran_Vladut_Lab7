using BranVladutLab7.Data;
using BranVladutLab7.Models;

namespace BranVladutLab7;

public partial class ListEntryPage : ContentPage
{
    readonly IShopListService service;

    public ListEntryPage(IShopListService service)
    {
        InitializeComponent();
        this.service = service;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadListsAsync();
    }

    async void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        await LoadListsAsync();
    }

    // Sarcina 3: tragere in jos pentru reimprospatare
    async void OnRefreshing(object? sender, EventArgs e)
    {
        await LoadListsAsync();
        refreshView.IsRefreshing = false;
    }

    async Task LoadListsAsync()
    {
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            await DisplayAlertAsync("Fără conexiune",
                "Verificați conexiunea la internet.", "OK");
            return;
        }

        try
        {
            var text = searchBar.Text;

            collectionView.ItemsSource = string.IsNullOrWhiteSpace(text)
                ? await service.GetShopListsAsync()
                : await service.SearchShopListsAsync(text);
        }
        catch (HttpRequestException ex)
        {
            await DisplayAlertAsync("Eroare",
                $"Listele nu au putut fi încărcate: {ex.Message}", "OK");
        }
    }

    async void OnShopListAddedClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object>
        {
            ["ShopList"] = new ShopList()
        });
    }

    async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ShopList slist)
            return;

        collectionView.SelectedItem = null;

        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object>
        {
            ["ShopList"] = slist
        });
    }
}
