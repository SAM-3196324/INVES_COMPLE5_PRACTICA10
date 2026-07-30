namespace INVES_COMPLE5_3196324
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            // Validar que ambos valores sean numéricos y mayores que cero
            if (double.TryParse(entry1.Text, out double baseRect) &&
                double.TryParse(entry2.Text, out double altura) &&
                baseRect > 0 && altura > 0)
            {
                // Cálculos
                double perimetro = 2 * (baseRect + altura);
                double superficie = baseRect * altura;

                // Mostrar resultados
                lblResultado.Text = $"Perímetro: {perimetro}\nSuperficie: {superficie}";
            }
            else
            {
                await DisplayAlert("Error", "Por favor ingresa valores numéricos positivos para la base y la altura.", "OK");
            }
        }
    }
}