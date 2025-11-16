using Microsoft.Maui.Controls;

namespace CalculoCombustivelMAUI;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCalcularClicked(object sender, EventArgs e)
    {
        // Coleta os valores dos campos
        string marca = MarcaEntry.Text?.Trim();
        string modelo = ModeloEntry.Text?.Trim();
        string etanolText = EtanolEntry.Text?.Trim();
        string gasolinaText = GasolinaEntry.Text?.Trim();

        // Validações básicas
        if (string.IsNullOrEmpty(marca) || string.IsNullOrEmpty(modelo))
        {
            ResultadoLabel.Text = "Erro: Preencha a marca e o modelo do veículo.";
            ResultadoLabel.TextColor = Colors.Red;
            return;
        }

        if (!double.TryParse(etanolText, out double precoEtanol) || !double.TryParse(gasolinaText, out double precoGasolina))
        {
            ResultadoLabel.Text = "Erro: Insira valores numéricos válidos para os preços.";
            ResultadoLabel.TextColor = Colors.Red;
            return;
        }

        if (precoEtanol <= 0 || precoGasolina <= 0)
        {
            ResultadoLabel.Text = "Erro: Os preços devem ser maiores que zero.";
            ResultadoLabel.TextColor = Colors.Red;
            return;
        }

        // Lógica de cálculo: Razão típica de 0.7 (etanol compensa se for < 70% do preço da gasolina)
        double razao = precoEtanol / precoGasolina;
        string resultado;

        if (razao < 0.7)
        {
            resultado = $"O etanol está compensando para o seu {marca} {modelo}.";
            ResultadoLabel.TextColor = Colors.Green; // Verde para etanol
        }
        else
        {
            resultado = $"A gasolina está compensando para o seu {marca} {modelo}.";
            ResultadoLabel.TextColor = Colors.Blue; // Azul para gasolina
        }

        // Exibe o resultado
        ResultadoLabel.Text = resultado;
    }
}