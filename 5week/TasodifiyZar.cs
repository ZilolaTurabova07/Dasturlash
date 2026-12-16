namespace TasodifiyZar
{
	public class Program
	{
		public static void Main()
		{
			int[] zarlar = new int[5];
			Random rnd = new Random();

			for (int i = 0; i < zarlar.Length; i++)
			{
				zarlar[i] = rnd.Next(1, 7);
				Console.Write(zarlar[i] + " ");
			}
		}
	}
}
