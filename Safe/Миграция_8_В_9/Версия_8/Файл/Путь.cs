namespace Версия_8
{
	public
	static
	partial
	class
	Файл
	{
		private
		static
		string
		путь =
		null;




		/// <summary>
		/// Путь к файлу сейфа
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
					$"{Утилиты.Процесс.Текущий.Папка_Исполнимого_Файла}\\Safe.encrypted";
				}




				return
				путь;
			}
		}
	}
}
