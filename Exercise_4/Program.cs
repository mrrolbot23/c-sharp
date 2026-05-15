namespace Exercise_4
{
    class Program
    {
        static void Main(string[] args)
        {
            int firstNumber = 130;

            int secondNumber = 10;

            int remainder = firstNumber % secondNumber;

            Console.WriteLine($"Remainder 1: {remainder}");

            firstNumber = 115;
            int remainder2 = firstNumber % secondNumber;
            
            Console.WriteLine($"Remainder 2: {remainder2}");
        }
    }
}