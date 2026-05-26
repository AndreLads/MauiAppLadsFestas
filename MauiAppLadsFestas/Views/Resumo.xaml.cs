namespace MauiAppLadsFestas.Views;

public partial class Resumo : ContentPage
{
	public string Nome { get; set; }
	public DateTime DataSelecionada { get; set; }
    public int QuantidadeConvidados { get; set; }

	public int TotalSalgados { get; set; }

	public decimal ValorTotal { get; set; }

    public Resumo(string nome,DateTime dataSelecionada, int quantidadeConvidados, int totalSalgados, decimal valorTotal)
	{
		InitializeComponent();

		// lblResumo.Text = $"Olá {nome}, {dataSelecionada}";

		Nome = nome;
        DataSelecionada = dataSelecionada;
        QuantidadeConvidados = quantidadeConvidados;
        TotalSalgados = totalSalgados;
		ValorTotal = valorTotal;

        BindingContext = this;
	}

    public Resumo(string nome, DateTime dataSelecionada, int quantidadeConvidados, int totalSalgados)
    {
        Nome = nome;
        DataSelecionada = dataSelecionada;
        QuantidadeConvidados = quantidadeConvidados;
        TotalSalgados = totalSalgados;
    }

    private async void btnFinalizar_Clicked(object sender, EventArgs e)
    {
		try
		{
			await Navigation.PushAsync(new Home());

		} catch (Exception ex)
		{
			DisplayAlertAsync("Ops", ex.Message, "OK");
		}
    }

    private async void btnVoltar_Clicked(object sender, EventArgs e)
    {
		try
		{
			await Navigation.PopAsync();

		} catch (Exception ex)
		{
			DisplayAlertAsync("Ops", ex.Message, "OK");
		}
    }
}