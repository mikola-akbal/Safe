namespace Safe
{
	public
	static
	partial
	class
	Лицензия
	{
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
				if (File.Exists(Путь) == false)
				{
					return
					false;
				}




				byte[]
				Подпись =
				File.ReadAllBytes(Путь);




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
}
