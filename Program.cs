namespace LeetCode_2235
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.Write("第一個數字：");
            int a = int.Parse(Console.ReadLine());
            Console.Write("第二個數字：");
            int b = int.Parse(Console.ReadLine());

            Console.Write("二相加等於：");
            Console.Write(Sum(a, b));
            Console.Read();

         
            int Sum(int num1, int num2)
            {
                

              
                int twoNumbers = 0;
                twoNumbers = num1 + num2;

              
                int result = 0;
                result = twoNumbers;
                return result;


            }
        }
    }
}