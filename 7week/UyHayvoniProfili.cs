namespace UyHayvoniProfili
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("=== UY HAYVONI PROFILI ===");

            Console.Write("Hayvonning nomi: ");
            string nomi = Console.ReadLine();

            Console.Write("Hayvonning turi (masalan: mushuk, kuchuk): ");
            string turi = Console.ReadLine();

            Console.Write("Hayvonning yoshi: ");
            int yoshi = int.Parse(Console.ReadLine()!);

            Console.WriteLine("/n**********************************************");
            Console.WriteLine("        UY HAYVONI PROFILI         ");
            Console.WriteLine("************************************************");
            Console.WriteLine($"Nomi: {nomi}");
            Console.WriteLine($"Turi: {turi}");
            Console.WriteLine($"Yoshi: {yoshi} yosh");
            Console.WriteLine("************************************************");
        }
    }
}
