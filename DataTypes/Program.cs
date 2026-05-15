namespace DataTypes
{
    class Program
    {
        static void Main(string[] args)
        {
            // int x;
            // int y;
            // int z;

            int x, y, z;
            
            int age = 34;
            Console.WriteLine(age);
            Console.WriteLine($"Int min value: {int.MinValue}");
            Console.WriteLine($"Int max value: {int.MaxValue}");

            long bigNumber = 9393939393L;
            Console.WriteLine(bigNumber);
            Console.WriteLine($"Long min value: {long.MinValue}");
            Console.WriteLine($"Long max value: {long.MaxValue}");

            double negativeDouble = -55.20D;
            Console.WriteLine(negativeDouble);
            Console.WriteLine($"Double max value: {double.MaxValue}");
            Console.WriteLine($"Double max value: {double.MinValue}");

            float precision = 5.000001F;
            Console.WriteLine($"Float min value: {float.MinValue}");
            Console.WriteLine($"Float max value: {float.MaxValue}");

            decimal money = 14.99M;
            Console.WriteLine(money);
            Console.WriteLine($"Decimal min value: {decimal.MinValue}");
            Console.WriteLine($"Decimal max value: {decimal.MaxValue}");

            bool isStudent = true;

            bool isEnrolled = false;

            const int year = 2026;
            
            Console.ReadLine();
        }
    }
}