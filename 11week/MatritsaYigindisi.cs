namespace MatritsaYigindisi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] matritsa = {
                { 1, 2, 3 },
                { 4, 5, 6 },
                { 7, 8, 9 }
            };

            int umumiyYigindi = 0;

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    umumiyYigindi += matritsa[i, j];
                }
            }

            Console.WriteLine("3x3 matritsa elementlari yig'indisi: " + umumiyYigindi);
        }
    }
}
