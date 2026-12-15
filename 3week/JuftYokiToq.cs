namespace JuftYokiToq
{
	public class Program
	{
		static void Main()
		{
			Console.WriteLine("Son kiriting:");
			int son = int.Parse(Console.ReadLine());

			string natija = (son % 2 == 0) ? "Juft son" : "Toq son";
			Console.WriteLine(natija);
		}
	}
}
