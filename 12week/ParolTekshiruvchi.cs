namespace ParolTekshiruvchi
{
	public class Program
	{
		static void Main ()
		{
			Console.Write("Parolni kiriting: ");
			string parol = Console.ReadLine();
			bool kattaBor = false, kichikBor = false, raqamBor = false, maxsusBor = false;
			string maxsusBelgilar = "@#$%";

			foreach (char c in parol )
			{
				if (char.IsUpper(c)) kattaBor = true;
				if (char.IsLower(c)) kichikBor = true;
				if (char.IsDigit(c)) raqamBor = true;
				if (maxsusBelgilar.Contains(c)) maxsusBor = true;
			}
			if (kattaBor && kichikBor && raqamBor && maxsusBor && parol.Length >= 8)
				Console.WriteLine("Parol KUCHLI!");
			else
				Console.WriteLine("Parol ZAIF! (Katta/kichik harf, raqam, !@#$% va kamida 8 ta belgi kerak)!");
				
		}
	}
}
