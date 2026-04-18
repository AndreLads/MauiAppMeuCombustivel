namespace MauiAppMeuCombustivel
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                double etanol = Convert.ToDouble(txt_etanol.Text);
                double gasolina = Convert.ToDouble(txt_gasolina.Text);
                string msg = "";

                if (etanol <= (gasolina * 0.7))
                {
                    msg = "O Etanol está compensando";
                }
                else
                {
                    msg = "A Gasolina está compensando";
                }

                await DisplayAlertAsync("Calculado", msg, "OK");

            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Ops", ex.Message, "Fechar");
            }

        } // Fechando o método do clique do botão
    } // Fechando a classe MainPage
} // Fechando o namespace MauiAppMeuCombustivel
