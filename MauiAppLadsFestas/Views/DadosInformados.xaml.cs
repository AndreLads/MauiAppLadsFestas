namespace MauiAppLadsFestas.Views;

public partial class DadosInformados : ContentPage
{
    private object nomeDigitado;
    
    public DadosInformados(string nomeDigitado)
	{
		InitializeComponent();

        dataEvento.MinimumDate = DateTime.Now;
        dataEvento.MaximumDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month + 2, DateTime.Now.Day);

         lblNome.Text = $"Olá {nomeDigitado}, tudo bem?";

        this.nomeDigitado = nomeDigitado;

    }

    private async void btnCalcular_Clicked(object sender, EventArgs e)
    {
        try
        {
            string nome = (string)this.nomeDigitado;

            // string nome = lblNome.Text;

            DateTime dataSelecionada = (DateTime)dataEvento.Date;

            int QuantidadeConvidados = int.Parse(quantidadeConvidados.Text);

            int totalSalgados = QuantidadeConvidados * 15;

            decimal valorTotal = totalSalgados * decimal.Parse(valorUnitario.Text);

            await Navigation.PushAsync(new Resumo(nome, dataSelecionada, QuantidadeConvidados, totalSalgados, valorTotal));

        } catch (Exception ex)
        {
            DisplayAlertAsync("Ops", ex.Message, "OK");
        }
    }

    private void dataEvento_DateSelected(object sender, DateChangedEventArgs e)
    {
        DatePicker funcao = sender as DatePicker;

        DateTime dataSelecionada = (DateTime)funcao.Date;
    }

    private async void btnVoltar_Clicked(object sender, EventArgs e)
    {
        try
        {
            await Navigation.PopAsync();

        } catch (Exception ex)
        {
            DisplayAlertAsync("Ops", ex.Message,"OK");
        }
    }
}