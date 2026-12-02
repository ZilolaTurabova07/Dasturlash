namespace OzingHaqingdaProfil
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== O'ZING HAQINGDA PROFIL YARATISH ===");

            Console.Write("1. Ism va familiyangiz:");
            string ismFamiliya = Console.ReadLine()!;

            Console.Write("2. Yoshingiz:");
            int yosh = int.Parse(Console.ReadLine()!);

            Console.Write("3. Tug'ilgan shahringiz/viloyatingiz:");
            string shahar = Console.ReadLine()!;

            Console.Write("4. O'qish yoki ish joyingiz:");
            string oqish = Console.ReadLine()!;

            Console.Write("5. Sevimli mashg'ulotingiz (Xobbi):");
            string xobbi = Console.ReadLine()!;

            Console.Write("6. Sevimli dasturlash tilingiz:");
            string dasturlashTili = Console.ReadLine()!;

            Console.Write("7. Sevimli taomingiz:");
            string sevimliTaom = Console.ReadLine()!;

            Console.WriteLine("\n============================================================");
            Console.WriteLine("         O'ZING HAQINGDA PROFIL           ");
            Console.WriteLine("============================================================");
            Console.WriteLine($"Ism-familiya: {ismFamiliya}");
            Console.WriteLine($"Yosh: {yosh} yosh");
            Console.WriteLine($"Manzil: {shahar}");
            Console.WriteLine($"O'qish/Ish: {oqish}");
            Console.WriteLine($"Xobbi: {xobbi}");
            Console.WriteLine($"Dasturlash tili: {dasturlashTili}");
            Console.WriteLine($"Sevimli taom: {sevimliTaom}");
            Console.WriteLine("===============================================================");
        }
    }
}
