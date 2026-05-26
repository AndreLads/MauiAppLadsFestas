using MauiAppLadsFestas.Models;
using Microsoft.Extensions.DependencyInjection;

namespace MauiAppLadsFestas
{
    public partial class App : Application
    {
        public List<Tipo> TiposSalgados = new List<Tipo>
        {
            new Tipo()
            {
                Descricao = "Congelado",
                Churros = 70.00,
                Pastel = 50.00
            },

            new Tipo()
            {
                Descricao = "Frito",
                Churros = 80.00,
                Pastel = 60.00
            },
        };



        
        public App()
        {
            InitializeComponent();
            MainPage = new NavigationPage(new Views.Home()); // Define Home como página inicial do aplicativo
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = base.CreateWindow(activationState);

            window.Width = 400;
            window.Height = 600;

            return window;
        }
    }
}