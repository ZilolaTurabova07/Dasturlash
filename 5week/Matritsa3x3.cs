namespace Matritsa3x3
{
	public class Program
	{
		public static void Main()
		{
			int[,] matritsa = new int[3, 3];
			int qiymat = 1;

			for (int i = 0; i < matritsa.GetLength(0); i++)
			{
				for (int j = 0; j < matritsa.GetLength(1); j++)
				{
					matritsa[i, j] = qiymat++;
					Console.Write(matritsa[i, j] + " ");
				}
				Console.WriteLine();
			}
		}
	}
}
