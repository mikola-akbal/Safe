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
		string
		путь =
		null;




		/// <summary>
		/// Путь к файлу лицензии
		/// </summary>
		private
		static
		string
		Путь
		{
			get
			{
				if (путь == null)
				{
					путь =
					$"{Утилиты.Процесс.Текущий.Папка_Исполнимого_Файла}\\Safe.license";
				}




				return
				путь;
			}
		}
	}
}
