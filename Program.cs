namespace Exercicito_de_pratica
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Usuario u1 = new Usuario();
              u1.Idade = 18;
              u1.Nome = "Sales";

            List <INotificador> Plataformas  = new List<INotificador>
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
        public string Nome { get; set; }

        private int idade;
        public int Idade 
        {
            get
            {
                return idade;
            }

            set
            {
                if (value < 0)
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
