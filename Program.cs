namespace Exercicito_de_pratica;

internal class Program
{
    static void Main(string[] args)
    {
        var notificadores = CriarNotificadores();

        if (!TentarCadastrarUsuario(out Usuario usuario))
            return;

        EnviarBoasVindas(notificadores, usuario);
    }

    static List<INotificador> CriarNotificadores() =>
    [
        new NotificadorEmail(),
        new NotificadorSMS()
    ];

    static bool TentarCadastrarUsuario(out Usuario usuario)
    {
        usuario = new Usuario();

        try
        {
            Console.Write("Digite seu nome: ");
            usuario.Nome = Console.ReadLine() ?? string.Empty;

            Console.Write("Digite sua idade: ");
            string idadeTexto = Console.ReadLine() ?? string.Empty;

            if (!int.TryParse(idadeTexto, out int idade))
                throw new ArgumentException("Idade inválida. Digite um número inteiro.");

            usuario.Idade = idade;
            return true;
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Erro: {ex.Message}");
            return false;
        }
    }

    static void EnviarBoasVindas(IEnumerable<INotificador> notificadores, Usuario usuario)
    {
        string mensagem = $"Bem-vindo, {usuario.Nome}!";

        foreach (var notificador in notificadores)
            notificador.Enviar(mensagem);
    }
}

class Usuario
{
    private string nome = string.Empty;
    private int idade;

    public string Nome
    {
        get => nome;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Nome não pode ser vazio.");

            nome = value.Trim();
        }
    }

    public int Idade
    {
        get => idade;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Idade deve ser maior que zero.");

            idade = value;
        }
    }
}

interface INotificador
{
    void Enviar(string mensagem);
}

class NotificadorEmail : INotificador
{
    public void Enviar(string mensagem) =>
        Console.WriteLine($"[EMAIL] Enviando: {mensagem}");
}

class NotificadorSMS : INotificador
{
    public void Enviar(string mensagem) =>
        Console.WriteLine($"[SMS] Enviando: {mensagem}");
}
