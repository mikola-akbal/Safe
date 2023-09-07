using System.Text;
using Утилиты;




namespace
Safe.Формы
{
	public
	partial
	class
	Form_Лицензия
	{
		private
		static
		string
		mailto =
		null;




		private
		static
		string
		Mailto
		{
			get
			{
				if (mailto == null)
				{
					const string Пробел = "%20";

					const string Равно = "%3d";

					const string Двоеточие = "%3a";

					const string Новая_Строка = "%0a";




					var
					Строитель_Строки =
					new StringBuilder();




					Строитель_Строки.Append("mailto:safe.licensing@gmail.com");

					Строитель_Строки.Append("?");

					Строитель_Строки.Append($"subject=Acquiring{Пробел}license");

					Строитель_Строки.Append("&");

					Строитель_Строки.Append($"body=ComputerHash{Двоеточие}{Новая_Строка}{Лицензия.Хэш_Компьютера.В_Строку()}{Новая_Строка}");

					for (int Индекс = 0; Индекс < 64; Индекс++)
					{
						Строитель_Строки.Append(Равно);
					}

					for (int Индекс = 0; Индекс < 5; Индекс++)
					{
						Строитель_Строки.Append(Новая_Строка);
					}




					mailto =
					Строитель_Строки.ToString();
				}




				return
				mailto;
			}
		}
	}
}
