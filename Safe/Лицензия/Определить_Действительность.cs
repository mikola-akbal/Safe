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




			// проверить откр. ключи и хэш компьютера
		}
	}
}
