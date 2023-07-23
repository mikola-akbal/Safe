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
		/// Возвращает bool - действительна ли Лицензия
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
		/// Определяет действительность Лицензии
		/// </summary>
		private
		static
		bool
		Определить_Действительность()
		{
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
