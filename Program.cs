namespace _2235
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Console.Write("第一個數字：");
            int a = int.Parse(Console.ReadLine());
            Console.Write("第二個數字：");
            int b = int.Parse(Console.ReadLine());

            Console.Write("二相加等於：");
            Console.Write(Sum(a, b));
            Console.Read();
             //1.函式 2.回傳值int{}, 3.輸入參數num1,num2
             int Sum(int num1, int num2)
        {

            //1.輸入
            //int num1 ; //範例一
            //int num2 ; //範例二


            //處理
            int touNumbers;
            touNumbers = num1 + num2;





            //輸出
            int result;
            result = touNumbers;
            return result;
        }
    }
    }
}
