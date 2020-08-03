using System;

namespace Секреты.Версия_1
{
	public static class Преобразовать_Версию_1_В_Версию_2
	{
		public static void Выполнить(string Пароль)
		{
			Шифрование.Установить_Пароль(Пароль);

			Файл.Открыть();




			var Данные = new Данные();




			if (Data.LastSave != null)
			{
				Данные.Последнее_Сохранение = (DateTime)Data.LastSave;
			}
			else
			{
				Данные.Последнее_Сохранение = DateTime.Now;
			}




			var Общая_Группа = new Группа();

			Общая_Группа.Id = Guid.NewGuid();

			Общая_Группа.Имя = "Общая группа";

			Данные.Группы.Add(Общая_Группа);




			foreach (var Entry in Data.Entries)
			{
				var Запись = new Запись();

				Запись.Id = Guid.NewGuid();

				Запись.Имя = Entry.Name;
				Запись.URL = Entry.URL;
				Запись.Логин = Entry.Login;
				Запись.Пароль = Entry.Password;
				Запись.Email = Entry.Email;
				Запись.Серийный_Номер = Entry.Serial;
				Запись.Телефон = Entry.Phone;
				Запись.Информация = Entry.Info;

				if (Entry.GeneratePasswordParameters != null)
				{
					Запись.Параметры_Генерирования_Пароля.Длина = Entry.GeneratePasswordParameters.Length;
					Запись.Параметры_Генерирования_Пароля.Большие_Латинские = Entry.GeneratePasswordParameters.LatinUpper;
					Запись.Параметры_Генерирования_Пароля.Маленькие_Латинские = Entry.GeneratePasswordParameters.LatinLower;
					Запись.Параметры_Генерирования_Пароля.Числа = Entry.GeneratePasswordParameters.Numbers;
					Запись.Параметры_Генерирования_Пароля.Подчёркивание = Entry.GeneratePasswordParameters.Underline;
					Запись.Параметры_Генерирования_Пароля.Специальные = Entry.GeneratePasswordParameters.Special;
					Запись.Параметры_Генерирования_Пароля.Двойная_Кавычка = Entry.GeneratePasswordParameters.DoubleQuote;
					Запись.Параметры_Генерирования_Пароля.Одинарная_Кавычка = Entry.GeneratePasswordParameters.SingleQuote;
					Запись.Параметры_Генерирования_Пароля.Обратный_Слэш = Entry.GeneratePasswordParameters.BackSlash;
				}

				Общая_Группа.Записи.Add(Запись);
			}




			Секреты.Файл.Сохранить(Данные, Пароль);
		}
	}
}
