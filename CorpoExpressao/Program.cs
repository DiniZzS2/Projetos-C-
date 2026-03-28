using System.Net;

namespace CorpoExpressao
{
    internal class Program
    {

        public static decimal CalcularPrecoFinal(decimal preco, decimal taxa = 0.12m) => preco + (preco * taxa);
        //{
           // preco = preco + (preco * taxa);
           // return preco;
       // }
        static void Main(string[] args)
        {
            decimal valorProduto = 100.00m;
            decimal resultado = CalcularPrecoFinal(valorProduto);
            Console.WriteLine($"Preço original: {valorProduto:C}");
            Console.WriteLine($"Preço com taxa padrão (12%): {resultado:C}");
            Console.WriteLine($"Preço com taxa de 20%:" + $"{CalcularPrecoFinal(valorProduto, 0.20m):C}");
        }
    }
}
