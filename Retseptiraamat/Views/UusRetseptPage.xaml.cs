using Retseptiraamat.Models;
using Retseptiraamat.Services;

namespace Retseptiraamat.Views;

public partial class UusRetseptPage : ContentPage
{
	public UusRetseptPage()
	{
		InitializeComponent();
	}

	private void OnSaveClicked(object sender, EventArgs e)
	{
		if (string.IsNullOrWhiteSpace(nimiEntry.Text) ||
			string.IsNullOrWhiteSpace(kategooriaEntry.Text) ||
			string.IsNullOrWhiteSpace(piltEntry.Text))
		{
			DisplayAlertAsync("Viga", "Kõik väljad peavad olema täidetud!", "OK");
			return;
		}

		var retsept = new Retsept
		{
			Name = nimiEntry.Text,
			Category = kategooriaEntry.Text,
			ImageUrl = piltEntry.Text,
		};

		FailService.Save(retsept);
        DisplayAlertAsync("OK", $"Lisatud: {retsept.Name}", "OK");

        nimiEntry.Text = "";
        kategooriaEntry.Text = "";
        piltEntry.Text = "";
    }
}