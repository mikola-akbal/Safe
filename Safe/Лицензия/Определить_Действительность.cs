using Утилиты;




namespace Safe
{
	public
	static
	partial
	class
	Лицензия
	{
		/// <summary>
		/// Определяет действительность Лицензии для этого компьютера
		/// </summary>
		private
		static
		bool
		Определить_Действительность()
		{
			if (Directory.Exists(Папка) == false)
			{
				Directory.CreateDirectory(Папка);
			}




			var
			Пути =
			Directory.EnumerateFiles(Папка);




			foreach (string Путь in Пути)
			{
				bool
				Действительность =
				Определить_Действительность(Путь);




				if (Действительность == true)
				{
					return
					true;
				}
			}




			return
			false;
		}




		/// <summary>
		/// Определяет действительность указанной Лицензии для этого компьютера
		/// </summary>
		/// 
		/// <param name="Путь">Путь к файлу лицензии</param>
		private
		static
		bool
		Определить_Действительность(string Путь)
		{
			Int64
			Размер_Файла;




			try
			{
				Размер_Файла =
				Утилиты.Файл.Получить_Размер_Путём_Открытия_И_Закрытия(Путь);
			}
			catch (DirectoryNotFoundException)
			{
				return
				false;
			}
			catch (FileNotFoundException)
			{
				return
				false;
			}




			// Здравый смысл

			if (Размер_Файла > 100 * 1024)
			{
				return
				false;
			}




			Криптография.Сертификат
			Сертификат;




			try
			{
				Сертификат =
				Криптография.Сертификат.Прочитать(Путь);
			}
			catch (Exception)
			{
				return
				false;
			}




			if
			(
				Массив_Байтов.Одинаковые
				(
					Safe.Лицензия.Открытые_Ключи.Exponent,
					Сертификат.Открытые_Ключи.Exponent
				) == false
			)
			{
				return
				false;
			}




			if
			(
				Массив_Байтов.Одинаковые
				(
					Safe.Лицензия.Открытые_Ключи.Modulus,
					Сертификат.Открытые_Ключи.Modulus
				) == false
			)
			{
				return
				false;
			}




			bool
			Подпись_Правильная =
			Сертификат.Проверить_Подпись();




			if (Подпись_Правильная == false)
			{
				return
				false;
			}




			var
			Атрибут_Хэш_Компьютера =
			Сертификат.Атрибуты.Получить("ComputerHash");




			if (Атрибут_Хэш_Компьютера == null)
			{
				return
				false;
			}




			if ((Атрибут_Хэш_Компьютера.Значение is byte[]) == false)
			{
				return
				false;
			}




			byte[]
			Хэш_Компьютера_В_Сертификате =
			Атрибут_Хэш_Компьютера.Значение as byte[];




			if
			(
				Массив_Байтов.Одинаковые
				(
					Safe.Лицензия.Хэш_Компьютера,
					Хэш_Компьютера_В_Сертификате
				) == false
			)
			{
				return
				false;
			}




			var
			Атрибут_Время_Начала =
			Сертификат.Атрибуты.Получить("BeginTime");




			if (Атрибут_Время_Начала != null)
			{
				if (Атрибут_Время_Начала.Значение is DateTime)
				{
					var
					Время_Начала =
					(DateTime)
					Атрибут_Время_Начала.Значение;




					if (DateTime.UtcNow < Время_Начала)
					{
						return
						false;
					}
				}
			}




			var
			Атрибут_Время_Окончания =
			Сертификат.Атрибуты.Получить("EndTime");




			if (Атрибут_Время_Окончания != null)
			{
				if (Атрибут_Время_Окончания.Значение is DateTime)
				{
					var
					Время_Окончания =
					(DateTime)
					Атрибут_Время_Окончания.Значение;




					if (Время_Окончания < DateTime.UtcNow)
					{
						return
						false;
					}
				}
			}




			return
			true;
		}
	}
}
