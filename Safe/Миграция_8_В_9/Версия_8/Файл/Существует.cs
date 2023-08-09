namespace Версия_8
{
	public
	static
	partial
	class
	Файл
	{
		/// <summary>
		/// Возвращает bool - существует ли Файл?
		/// </summary>
		public
		static
		bool
		Существует
		{
			get
			{
				if (File.Exists(Путь) == true)
				{
					return
					true;
				}




				if (Утилиты.Файл.Открыть_И_Закрыть_Существующий_Для_Чтения(Путь) == true)
				{
					return
					true;
				}




				return
				false;
			}
		}
	}
}
