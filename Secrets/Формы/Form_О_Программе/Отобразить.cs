using System.Reflection;
using System.Text;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_О_Программе
	{
		private
		void
		Отобразить()
		{
			var
			Строитель_Строки =
			new StringBuilder(1000);




			Строитель_Строки.Append("Секреты");

			Строитель_Строки.Append("\r\n");




			var
			Права_Копирования =
			Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyCopyrightAttribute>();

			Строитель_Строки.Append(Права_Копирования.Copyright);

			Строитель_Строки.Append("\r\n");




			var
			Версия =
			Assembly.GetExecutingAssembly().GetName().Version;

			Строитель_Строки.Append($"Версия программы: {Версия.Major}.{Версия.Revision}");

			Строитель_Строки.Append("\r\n\r\n");




			if (Хранилище.Существует)
			{
				Строитель_Строки.Append($"Версия хранилища: {Хранилище.Версия_Major()}");

				Строитель_Строки.Append("\r\n\r\n");
			}




			Строитель_Строки.Append("Хэш пароля: SHA2-256");

			Строитель_Строки.Append("\r\n");

			Строитель_Строки.Append("Шифрование: AES-256 Random Delta");

			Строитель_Строки.Append("\r\n\r\n");




			string
			Строка =
			Строитель_Строки.ToString();




			TextBox_О_Программе.Text = Строка;
		}
	}
}
