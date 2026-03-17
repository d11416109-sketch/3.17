using System.Data;

namespace _3._17
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Test joe,tom,mary;

            joe = new Test();
            mary = new Test();

            joe.Mid = 80;
            joe.Final = 90;

            mary.Mid = 60;
            mary.Final = 66;

            Console.WriteLine("Joe's average: " + joe.GetAvg());
            tom = joe;

            Console.WriteLine("Tom's average: " + tom.GetAvg());
            joe.SetGrade(99,100);
            Console.WriteLine("Joe's average: " + joe.GetAvg());
        }
    }
}
