using Contatos.Infrastructure.IoC;
using Contatos.UI.Helpers;
namespace Contatos.UI;
//testeeeee

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        // 1. Lê a URL da API do appsettings.json
        ConfiguracaoApp config;
        try
        {
            config = ConfiguracaoApp.Carregar();
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Erro",
            MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        // 2. Configura o IoC
        IoC.Configure(config.BaseUrl, config.TimeoutSegundos);
        // 3. Abre a tela, já recebendo o serviço
        var tela = new FrmContatos(IoC.ContatoService());
        System.Windows.Forms.Application.Run(tela);
    }
}
