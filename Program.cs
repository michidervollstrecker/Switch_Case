namespace Tulpel_Rechner
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Wert für A eingeben: ");


            a

            double a = double.Parse(Console.ReadLine());
            double b = double.Parse(Console.ReadLine());





            Console.WriteLine("Wähle '+','-','*','/'");

            string operation = Console.ReadLine();
            double result;
            switch (operation)
            {
                case "+":
                    result = a + b; break;
                case "-":
                    result = a - b; break;
                case "*":
                    result = a * b; break;
                case "/":
                    result = a / b; break;
                default:
                    throw new Exception("Falsche Eingabe");
            }
            Console.WriteLine($"Ergebnis: {result}");
        }
    }
}














