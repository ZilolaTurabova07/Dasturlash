namespace RestoranHisob
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Taomlarning umumiy summasini kiriting (so'm):");
            double summa = double.Parse(Console.ReadLine()!);

            Console.Write("Chegirma kodini kiriting (bo'lmasa Enter bosing): ");
            string kod = Console.ReadLine()!.Trim().ToUpper();

            double chegirma = 0;

            if (kod == "STUDENT10" || kod == "STUDENT 10 ")
            {
                chegirma = summa * 0.10;
                Console.WriteLine($"Tabriklaymiz! 10% chegirma qo'llanildi: -{chegirma} so'm");
            }
            else if (!string.IsNullOrEmpty(kod))
            {
                Console.WriteLine("Kiritilgan promokod noto'g'ri yoki muddati o'tgan.");
            }

            double yakuniySumma = summa - chegirma;
            Console.WriteLine($"To'lanishi kerak bo'lgan summa: {yakuniySumma} so'm");
        }
    }
}
