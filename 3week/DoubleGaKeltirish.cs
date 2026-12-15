namespace DoubleGaKeltirish
{
	public class Program
	{
		public static void Main()
		{
			Console.WriteLine("Butun sonni kiriting: ");
			int son = int.Parse(Console.ReadLine());

			double kasrNatija = (double)son / 2;
			// Farqi: int bo'lganda 7 / 2 = 3 (kasr qismi tashlanadi),
			// (double) ga o'tkazilganda esa aniq 3.5 natija chiqadi.
			Console.WriteLine($"Butun bo'lish: {son / 2}");
			Console.WriteLine($"Dublega ga keltirib bo'lish: {kasrNatija}");
		}
	}
}
