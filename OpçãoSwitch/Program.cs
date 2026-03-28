namespace OpçãoSwitch
{
    internal class Program
    {
        static void Main(string[] args)
        {
            char comando = 'A';
            Console.WriteLine($"Comando Selecionado: {comando}");
            switch (comando)
            {
                case 'A':
                    Console.WriteLine("Ação: Abrir arquivo");
                    break;
                case 'D':
                    Console.WriteLine("Ação: Deletar arquivo");
                    break; ;
                case 'F':
                    Console.WriteLine("Ação: Fechar arquivo");
                    break;
                default:
                    Console.WriteLine("Ação: Comando inválido");
                    break;
            }

        }
    }
}
