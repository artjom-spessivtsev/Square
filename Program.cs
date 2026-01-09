namespace Square
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Sisesta ruudu suurus");
            //tärnidega (*)teha for loopiga ruut
            Console.WriteLine("Sisesta ristküliku külje mõõdud");

            Console.WriteLine("Pikkus");
            double length = double.Parse(Console.ReadLine());

            Console.WriteLine("Laius");
            double witdh = double.Parse(Console.ReadLine());

            for (int row = 1; row <= length; row++)
            {
                for (int col = 1; col <= witdh; col++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }

            //kui suurus on sisestatud, siis kuvab meile ümbermõõdu ja pindala
            Console.WriteLine("Ruudu pindala: " + (2 * length)  (2 * witdh));
            Console.WriteLine("Ruudu ümbermõõt: " + (2 * length) * 4);
        }
    }
}
