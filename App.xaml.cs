namespace CadastroEventosMAUI;

public partial class AppShell : Shell
{
    public AppShell()
    {
        NewMethod();

        // Registra rotas para navegação programática
        Routing.RegisterRoute(nameof(Views.CadastroEventoPage), typeof(Views.CadastroEventoPage));
        Routing.RegisterRoute(nameof(Views.ResumoEventoPage), typeof(Views.ResumoEventoPage));
    }

    private void NewMethod()
    {
        InitializeComponent();
    }
}