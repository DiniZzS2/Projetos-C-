namespace DeclarandoRecords
{
    internal class Program
    {
        public record Produto(int id, string Nome, decimal Preco);


        static void Main(string[] args)
        {
            var p1 = new Produto(1, "Notebook", 3200.00m);
            var p2 = p1 with { Preco = 4000.00m };
            Console.WriteLine($"Produto original (p1): {p1}");
            Console.WriteLine($"Segundo produto (p2): {p2}");
        }
    }
}
