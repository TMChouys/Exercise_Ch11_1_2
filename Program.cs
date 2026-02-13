namespace Exercise_Ch11_1_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double num = 15.2;
            int value1 = 10;
            int value2 = 15;
            int value3 = 20;
            Console.WriteLine("浮點數平方: " + MyMath.Square(num));
            Console.WriteLine("整數平方: " + MyMath.Square(value1));
            Console.WriteLine("2整數相加: " + MyMath.Plus(value1,
            value2));
            Console.WriteLine("3整數相加: " +
            MyMath.Plus(value1, value2, value3));
            Console.Read();

        }
    }
}
