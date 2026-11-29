namespace SonTaxminOyini
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Random random = new Random();
            int yashirinSon = random.Next(1, 101);
            int maksimalUrinish = 7;
            int urinishlarSoni = 0;
            bool topildi = false;

            Console.WriteLine("1 dan 100 gacha bo'lgan sonni taxmin qiling!");
            Console.WriteLine($"Sizda jami {maksimalUrinish} ta urinish bor.\n");

            while (urinishlarSoni < maksimalUrinish)
            {
                urinishlarSoni++;
                Console.Write($"{urinishlarSoni}-urinish. Son kiriting: ");
                int taxmin = Convert.ToInt32(Console.ReadLine());

                if (taxmin == yashirinSon)
                {
                    Console.WriteLine($"|nTbriklaymiz! Siz {urinishlarSoni}-urinishda yashirin sonni topdingiz!");
                    topildi = true;
                    break;
                }
                else if (taxmin < yashirinSon)
                {
                    Console.WriteLine("Kattaroq son kiriting.\n");
                }
                else
                {
                    Console.WriteLine("Kichikroq son kiriting.\n");
                }
            }
            if (!topildi)
            {
                Console.WriteLine("Ishdan chiqdingiz");
                Console.WriteLine($"Yashirin son {yashirinSon} edi.");
            }
        }
    }
