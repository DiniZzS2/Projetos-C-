namespace TokenField
{
    internal class Program
    {
        public class Config
        {
            public string Tema
            {
                get => field ?? "Padrão";
                set
                {
                    if (value is null)
                        throw new ArgumentNullException(nameof(value),"O tema não pode ser nulo");
                    field = value;  
                }
            }
        }
        static void Main(string[] args)
        {
            var minhaConfig = new Config();
            try
            {
                minhaConfig.Tema = "Dark Mode";
                Console.WriteLine($"Configuração Aplicada: " + $"{minhaConfig.Tema}");
                Console.WriteLine("Tentando atribuir null...");
                minhaConfig.Tema = null;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Erro capturado :" + $"{ex.ParamName} - {ex.Message}");
            }
        }
    }
}
