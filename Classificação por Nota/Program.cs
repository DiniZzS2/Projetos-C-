namespace Classificação_por_Nota
{   
    
    internal class Program
    {   
       
        static void Main(string[] args)
        {
            int nota = 55;
            Console.WriteLine($"A nota a ser classificada é: {nota}");
            
            if (nota < 50)
            {
                Console.WriteLine("Resultado: Abaixo de 50");
            }
            else if (nota < 70)
            {
                Console.WriteLine("Resultado: Abaixo de 70");
            }
            else if (nota < 90)
            {
                Console.WriteLine("Resultado: Abaixo de 90");
            }
            else
            {
                Console.WriteLine("Resultado: Acima de 90");
            }
        }
    }
}
