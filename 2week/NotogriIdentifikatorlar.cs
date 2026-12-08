namespace NotogriIdentifikatorlar
{
	class Program
	{
		static void  Main()
		{
			// 1. int 1son = 5;           ->Xato: Identifikator raqam bilan boshlanishi mumkin emas.
			// 2. string mening ismim;    ->Xato: O'zgaruvchi nomida bo'sh joy (probel) ishlatilmaydi.
			// 3. int class = 10;         ->Xato: "class" C# tilining zaxiralangan kalit so'zi.
			// 4. double narx$;           ->Xato: "$" maxsus belgisi taqiqlangan (faqat "-" mumkin).
			// 5. boll if = true;         ->Xato: "if" ham kalit so'z hisoblanadi.
			Console.WriteLine("Noto'g'ri identifikatorlar izoh sifatida keltirildi.");
    }
  }
}
