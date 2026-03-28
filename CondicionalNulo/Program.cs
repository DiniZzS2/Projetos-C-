namespace CondicionalNulo
{

    public class Cliente
    {
        public decimal Total { get; set; }  
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Cliente? meuCliente = new Cliente { Total = 100.00m };
            meuCliente?.Total += 50.00m;
            Console.WriteLine($"Total  do cliente: {meuCliente?.Total}");

            Cliente? clienteNulo = null;
            clienteNulo?.Total += 100.00m;
            Console.WriteLine($"Funcionamento normal");
        }
    }
}
