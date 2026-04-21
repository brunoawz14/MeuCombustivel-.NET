namespace MauiAppMeuCombustivel
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(System.Object sender, System.EventArgs e)
        {
            try
            {
                double etanol = Convert.ToDouble(txt_etanol.Text);
                double gasolina = Convert.ToDouble(txt_gasolina.Text);
                String marcadeveiculo = txt_marca.Text;
                String modelodeveiculo = txt_veiculo.Text;

                string msg = "";

                if (etanol <= (gasolina * 0.7))
                {
                    msg = $"O etanol está compensando para seu {marcadeveiculo} {modelodeveiculo}";


                }
                else
                {
                    msg = $"A gasolina está compensando para seu {marcadeveiculo} {modelodeveiculo}";
                }

                DisplayAlert("Calculado", msg, "OK");

            }
            catch (Exception ex)
            {
                DisplayAlert("Ops", ex.Message, "Fechar");
            }

        } // Fecha método
    } //Fecha Class
} // Fecha namespace