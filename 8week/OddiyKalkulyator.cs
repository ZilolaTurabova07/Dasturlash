namespace OddiyKalkulyator
{
     class Program
    {
        static void Main()
        {
            Console.Write("1-sonni kiriting:");
            double son1 = double.Parse(Console.ReadLine()!);
   
            Console.Write("Amal belgisini kiriting (+, -, *, /):");
            char amal = char.Parse(Console.ReadLine()!);

            Console.Write("2-sonni kiriting:");
            double son2 = double.Parse(Console.ReadLine()!);

            switch (amal)
            {
                case '+':
                    Console.WriteLine($"Natija: {son1 + son2}");
                    break;
                case '-':
                    Console.WriteLine($"Natija: {son1 - son2}");
                    break;
                case '*':
                    Console.WriteLine($"Natija: {son1 * son2}");
                    break;
                case '/':
                    if (son2 != 0)
                    {
                        Console.WriteLine($"Natija: {son1 / son2}");
                    }
                    else
                    {
                        Console.WriteLine("Xatolik:Nolga bo'lish mumkin emas!");
                    }
                    break;
                default:
                    Console.WriteLine(" Noto'g'ri amal belgisi kiritildi.");
                    break;
            }
        }
    }
}
