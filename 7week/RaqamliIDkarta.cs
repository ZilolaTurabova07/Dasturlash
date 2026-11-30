namespace RaqamliIDkarta
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("=== RAQAMLI ID KARTA YARATISH ===");

            Console.Write("Ismingiz: ");
            string ism = Console.ReadLine();

            Console.Write("Familiyangiz: ");
            string familiya = Console.ReadLine();

            Console.Write("Yoshingiz: ");
            int yosh = int.Parse(Console.ReadLine());

            Console.Write("Sevimli rangingiz: ");
            string sevimliRang = Console.ReadLine();

            Console.Write("Telefon raqamingiz: ");
            string telefonRaqam = Console.ReadLine();

            Console.WriteLine("\n==========================================");
            Console.WriteLine("         RAQAMLI ID KARTA                   ");
            Console.WriteLine("============================================");
            Console.WriteLine($"Ism:              {ism}");
            Console.WriteLine($"Familiya:         {familiya}");
            Console.WriteLine($"Yosh:             {yosh}");
            Console.WriteLine($"Sevimli rang:         {sevimliRang}");
            Console.WriteLine($"Telefon raqam:     {telefonRaqam}"); ;
            Console.WriteLine("============================================");
