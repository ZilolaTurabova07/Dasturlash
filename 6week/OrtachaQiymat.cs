namespace OrtachaQiymat
{
	public class Program
	{
		public static double Ortacha(params double[] sonlar)
		{
			if (sonlar.Length == 0) return 0;
			double yigindi = 0;
			foreach (double s in sonlar) yigindi += s;
			return yigindi / sonlar.Length;
		}
		static void Main()
		{
			Console.WriteLine("O'rtacha qiymat: " + Ortacha(10, 20, 30, 40));
		}
	}
}
