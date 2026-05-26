namespace MauiAppLadsFestas.Views;

public partial class Home : ContentPage
{
    private object nomeDigitado;

    public Home()
	{
		InitializeComponent();
	}

    private async void Button_Clicked(object sender, EventArgs e)
    {
        try
		{
            string nome = txt_nomeDigitado.Text; // Obtém o texto digitado no Entry

            await Navigation.PushAsync(new DadosInformados(nome)); // Navega para a página DadosInformados, passando o nome como parâmetro
        }
        catch (Exception ex)
		{
            await DisplayAlertAsync("Ops", ex.Message, "OK");
        }
    }
}