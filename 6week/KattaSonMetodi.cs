namespace KattaSonMetodi
{
	public class Program
	{
		public static int Katta(int a, int b)
		{
			return (a > b) ? a : b;
		}
		static void Main()
		{
			Console.WriteLine("Katta son: " + Katta(24, 19));
		}
	}
}
