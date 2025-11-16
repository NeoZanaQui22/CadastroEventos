using CadastroEventosMAUI.Models;
using System.Windows.Input;

namespace CadastroEventosMAUI.Views;

public partial class CadastroEventoPage : ContentPage
{
    public CadastroEventoPage()
    {
        InitializeComponent();
        BindingContext = new EventoViewModel();
    }
}

public class EventoViewModel
{
    public Evento Evento { get; set; } = new Evento();

    public ICommand CadastrarCommand => new Command(async () =>
    {
        // Navega para a página de resumo, passando o evento
        await Shell.Current.GoToAsync($"{nameof(ResumoEventoPage)}?evento={System.Text.Json.JsonSerializer.Serialize(Evento)}");
    });
}