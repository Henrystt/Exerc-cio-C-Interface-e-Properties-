namespace Exercicito_de_pratica
{
    internal class Program
    {
        static void Main(string[] args)
        {

            try
            {
                Usuario u1 = new Usuario();
                Console.Write("Digite seu Nome: ");
                u1.Nome = Console.ReadLine();
                Console.Write("Digite sua Idade: ");
                u1.Idade = int.Parse(Console.ReadLine());
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Erro capturado: {ex.Message}");

            }



            List<INotificador> Plataformas = new List<INotificador>
            {
                new NotificadorEmail(),
                new NotificadorSMS()
            };

            foreach (var U in Plataformas)
            {
                U.Enviar($"Bem vindo, {u1.Nome}!");
            }
            }
    }

    class Usuario
    {
        private string nome;
        public string Nome 
        {
            get 
            { 
                return nome;
            }

            set 
            {
                if (value == "")
                    throw new ArgumentException("Nome Vazio");

                nome = value;
            } 
        
        }

        private int idade;
        public int Idade 
        {
            get
            {
                return idade;
            }

            set
            {
                if (value < 0 || value == 0)
                    throw new ArgumentException("Idade não pode ser negativa");
                idade = value;
            }
        }

    }

    interface INotificador {
        void Enviar(string mensagem);
    }

    class NotificadorEmail : INotificador {
        public void Enviar(string mensagem)
        {
            Console.WriteLine($"[EMAIL] Enviando: {mensagem}");
        }
    }

    class NotificadorSMS : INotificador
    {
        public void Enviar(string mensagem)
        {
            Console.WriteLine($"[SMS] Enviando: {mensagem}");
        }

    }
}
