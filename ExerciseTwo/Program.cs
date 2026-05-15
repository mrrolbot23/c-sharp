namespace ExerciseTwo
{
    class Program
    {
        static void Main(string[] args)
        {
            const int firstNumber = 34; 
            const int secondNumber = 87; 
            const int thirdNumber = 63;

            const int total = firstNumber + secondNumber + thirdNumber;

            const double average = total / 3D;

            Console.WriteLine($"Total: {total}, Average: {Math.Round(average, 2)}.");
            
            
            Console.ReadLine();
        }
    }
}