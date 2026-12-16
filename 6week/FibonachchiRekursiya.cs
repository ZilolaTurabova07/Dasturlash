namespace FibonachchiRekursiya
{
	public class Program
	{
		public static int Fibonachchi(int n)
		{
			if (n <= 0) return 0;
			if (n == 1) return 1;
			return Fibonachchi(n - 1) + Fibonachchi(n - 2);
		}
		static void Main()
		{
			Console.WriteLine("6-Fibonachchi soni: " + Fibonachchi(6));
		}
	}
}
