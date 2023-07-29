namespace Safe
{
	public
	static
	partial
	class
	Лицензия
	{
		private
		static
		bool?
		действительна =
		null;




		/// <summary>
		/// Возвращает bool - действительна ли Лицензия для этого компьютера
		/// </summary>
		public
		static
		bool
		Действительна
		{
			get
			{
				if (действительна == null)
				{
					действительна =
					Определить_Действительность();
				}




				return
				(bool)действительна;
			}
		}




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




			if (Размер_Файла > Открытые_Ключи.Modulus.Length)
			{
				return
				false;
			}




			byte[]
			Подпись;




			try
			{
				Подпись =
				File.ReadAllBytes(Путь);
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




			using
			(
				var
				RSA =
				new Криптография.RSA(Открытые_Ключи)
			)
			{
				return
				RSA.Проверить_Подпись_Хэша
				(
					Хэш:		Хэш_Компьютера,
					Подпись:	Подпись
				);
			}
		}
	}
}
