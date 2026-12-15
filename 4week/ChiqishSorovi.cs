namespace ChiqishSorovi
{
	public class Program
	{
		static void Main()
		{
			int son;
			do
			{
				Console.Write("Chiqish uchun 0 kiriting: ");
				son = int.Parse(Console.ReadLine());
			} while (son != 0);
			Console.WriteLine("Dastur yakunlandi.");
		}
	}
}
