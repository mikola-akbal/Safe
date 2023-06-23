using System;
using Криптография;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Генерирование_Пароля
	{
		private
		string
		Сгенерировать_Пароль()
		{
			int
			Длина =
			int.Parse(TextBox_Длина.Text);




			if (Длина < 0)
			{
				throw
				new
				Exception($"Длина ({Длина}) < 0");
			}




			var
			Алфавит =
			Сформировать_Алфавит();




			if (Алфавит.Length <= 0)
			{
				throw
				new
				Exception($"Алфавит.Length ({Алфавит.Length}) <= 0");
			}




			string
			Пароль =
			Генератор_Криптографически_Сильных_Случайных_Паролей.Получить_Пароль
			(
				Алфавит,
				Длина
			);




			return
			Пароль;
		}
	}
}
