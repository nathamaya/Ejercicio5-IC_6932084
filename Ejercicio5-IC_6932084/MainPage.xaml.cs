namespace Ejercicio5_IC_6932084
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
          
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                //convierte la base y altura en numeros decimales
                double b = double.Parse(baseEntry.Text);
                double h = double.Parse(alturaEntry.Text);

                //verificamos si la base y altura es =0
                if (b <= 0 || h <= 0)
                {
                    resultadoLabel.Text = "Base y altura deben ser números positivos.";
                    return;
                }


                //calcula el perimetro
                double perimetro = 2 * (b + h);
                double superficie = b * h;

                //muestra los resultados con dos decimales
                resultadoLabel.Text = $"Perímetro: {perimetro:F2}\nSuperficie: {superficie:F2}";
            }
            catch
            {
                resultadoLabel.Text = "Por favor ingrese valores numéricos válidos.";
            }
        }
    }
}
