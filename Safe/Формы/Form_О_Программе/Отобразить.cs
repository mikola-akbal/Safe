using System.Reflection;
using System.Text;




namespace
Safe.Формы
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
			new
			StringBuilder(1000);




			Строитель_Строки.Append(Перевод.Получить("Safe"));

			Строитель_Строки.Append("\r\n");




			var
			Права_Копирования =
			Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyCopyrightAttribute>();

			Строитель_Строки.Append(Права_Копирования.Copyright);

			Строитель_Строки.Append("\r\n");




			var
			Версия =
			Assembly.GetExecutingAssembly().GetName().Version;

			Строитель_Строки.Append(Перевод.Получить("Версия Программы:") + $" {Версия.Major}.{Версия.Minor}");

			Строитель_Строки.Append("\r\n\r\n");




			if (Файл.Существует == true)
			{
				Строитель_Строки.Append(Перевод.Получить("Версия Файла:") + $" {Файл.Версия_Major()}");

				Строитель_Строки.Append("\r\n\r\n");
			}




			Строитель_Строки.Append(Перевод.Получить("Хэш пароля:") + " SHA-512");

			Строитель_Строки.Append("\r\n");

			Строитель_Строки.Append(Перевод.Получить("Шифрование:") + " AES-256 Random Delta");

			Строитель_Строки.Append("\r\n\r\n");




			string
			Строка =
			Строитель_Строки.ToString();




			TextBox_О_Программе.Text = Строка;
		}
	}
}
