namespace HaftalikVazifalar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] haftaKunlari = {
                "Dushanba", "Seshanba", "Chorshanba",
                "Payshanba", "Juma", "Shanba", "Yakshanba"
                };

            int[] vazifalarSoni = new int[7];

            Console.WriteLine("Hafta kunlari uchun vazifalar sonini kiriting:\n");
            for (int i = 0; i < 7; i++)
            {
                Console.Write($"{haftaKunlari[i]} kunidagi vazifalar soni: ");
                vazifalarSoni[i] = int.Parse(Console.ReadLine());
            }

            
            int maxVazifa = vazifalarSoni[0];
            string engBandKun = haftaKunlari[0];
            
            for (int i = 1; i < 7; i++)
            {
                if (vazifalarSoni[i] > maxVazifa)
                {
                    maxVazifa = vazifalarSoni[i];
                    engBandKun = haftaKunlari[i];
                }
            }

            Console.WriteLine("\n--------------------------------");
            Console.WriteLine($"Eng ko'p vazifali kun: {engBandKun} ({maxVazifa} ta vazifa)");

            Console.WriteLine();
        }
    }
}
