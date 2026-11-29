namespace BaxoAniqlovchi
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Ballni kiriting (0 - 100):");
            int ball = int.Parse(Console.ReadLine()!);

            if (ball < 0 || ball > 100)
            {
                Console.WriteLine("Xato! 0 dan 100 gacha bo'lgan son kiriting.");
            }
            else if (ball >= 90)
            {
                Console.WriteLine("Sizning bahoingiz: 5 (A'lo)");
            }
            else if (ball >= 70)
            {
                Console.WriteLine("Sizning bahoingiz: 4 (Yaxshi)");
            }
            else if (ball >= 60)
            {
                Console.WriteLine("Siznig bahoingiz: 3 (Qoniqarli)");
            }
            else if (ball >= 60)
            {
                Console.WriteLine("D");
            }
            else if (ball >= 50)
            {
                Console.WriteLine("Sizning bahoingiz: 2 (Qoniqarsiz)");
            }
        }
    }
}   
