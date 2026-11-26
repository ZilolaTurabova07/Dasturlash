namespace Sinf_jadvali
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            string[] fanlar = { "Matematika", "Fizika", "Informatika", "Kimyo", "Biologiya" };

            int[,] jadval = {
                 { 5, 4, 5, 4, 5 },
                 { 4, 3, 4, 5, 4 },
                 { 5, 5, 5, 4, 5 },
                 { 3, 4, 4, 3, 4 },
            };

            for (int j = 0; j < 5; j++)
            {
                double yigindi = 0;
                for (int i = 0; i < 4; i++)
                {
                    yigindi = yigindi + jadval[i, j];
                }
                double ortacha = yigindi / 4;
                Console.WriteLine(fanlar[j] + " o'rtachasi: " + ortacha);
            }
        }
    }
}
