namespace MassivYigindisi
{
	public class Program
	{
		public static void Main()
		{
			int[] sonlar = { 5, 12, 8, 21, 34, 7, 19, 45, 3, 10 };
			int yigindi = 0;

			for (int i = 0; i < sonlar.Length; i++)
			{
				yigindi += sonlar[i];
			}
			Console.WriteLine("Elementlar yig'indisi: " + yigindi);
		}
	}
}
