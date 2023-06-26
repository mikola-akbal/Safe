using System.IO;




namespace Сейф.Версия_4
{
	public
	static
	partial
	class
	Файл
	{
		/// <summary>
		/// Возвращает bool - существует ли файл?
		/// </summary>
		public
		static
		bool
		Существует()
		{
			if (File.Exists(Путь))
			{
				return true;
			}

			return false;
		}
	}
}
