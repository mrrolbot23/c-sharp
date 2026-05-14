namespace StringCharacters
{
    class Program
    {
        static void Main(string[] args)
        {
            string name = "Edwin";

            char initial = 'A';

            Console.WriteLine($"My name is {name}");
            
            Console.WriteLine($"my middle initial is {initial}");

            string textAge = "34";
            int age = Convert.ToInt32(textAge);
            Console.WriteLine(age);

            string textBigNumber = "9000000000";
            long bigNumber = Convert.ToInt64(textBigNumber);
            Console.WriteLine(bigNumber);

            string textNegativeDouble = "55.2";
            double negativeDouble = Convert.ToDouble(textNegativeDouble);
            Console.WriteLine(negativeDouble);

            string textPrecision = "5.000001";
            float precision = Convert.ToSingle(textPrecision);
            Console.WriteLine(precision);

            string textMoney = "15.95";
            decimal money = Convert.ToDecimal(textMoney);
            Console.WriteLine(money);

            Console.ReadLine();
        }
    }
}