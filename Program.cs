namespace Lab1._3_Homework_Kuzmina
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x = 5;
            Console.Write("Коэффициент a: ");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.Write("Коэффициент b: ");
            int b = Convert.ToInt32(Console.ReadLine());
            Console.Write("Коэффициент c: ");
            int c = Convert.ToInt32(Console.ReadLine());
            int f = (a * (int)Math.Pow(x, 2)) + b * x + c;
            Console.WriteLine("Значение функции: " + f);
            Console.ReadLine();

        }
    }
}
