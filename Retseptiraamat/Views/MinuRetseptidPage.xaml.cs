using Retseptiraamat.Models;
using Retseptiraamat.Services;

namespace Retseptiraamat.Views;

public partial class MinuRetseptidPage : ContentPage
{
	public MinuRetseptidPage()
	{
		InitializeComponent();
	}

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadData();
    }

    private void  LoadData()
    {
        var recipes = FailService.Read();

        var groups = recipes
            .GroupBy(r => r.Category)
            .Select(g => new ReceiptCategory(g.Key, g))
            .ToList();

        listView.ItemsSource = groups;
    }

    private void OnDeleteClicked(object sender, EventArgs e)
    {
        var menuItem = sender as MenuItem;
        var item = menuItem.BindingContext as Retsept;

        var all = FailService.Read();

        all.RemoveAll(x =>
            x.Name == item.Name &&
            x.Category == item.Category &&
            x.ImageUrl == item.ImageUrl);

        FailService.SaveAll(all);
        LoadData();
    }
}