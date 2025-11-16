using CadastroEventosMAUI.Models;
using System.Windows.Input;

namespace CadastroEventosMAUI.Views;

[QueryProperty(nameof(EventoJson), "evento")]
public partial class ResumoEventoPage : ContentPage
{
    private string _eventoJson;
    public string EventoJson
    {
        get => _eventoJson;
        set
        {
            _eventoJson = value;
            if (!string.IsNullOrEmpty(value))
            {
                Evento = System.Text.Json.JsonSerializer.Deserialize<Evento>(value);
                BindingContext = new ResumoViewModel(Evento);
            }
        }
    }

    public Evento Evento { get; set; }

    public ResumoEventoPage()
    {
        InitializeComponent();
    }
}

public class ResumoViewModel
{
    public Evento Evento { get; set; }

    public ResumoViewModel(Evento evento)
    {
        Evento = evento;
    }

    public ICommand VoltarCommand => new Command(async () =>
    {
        await Shell.Current.GoToAsync(".."); // Volta para a página anterior
    });
}