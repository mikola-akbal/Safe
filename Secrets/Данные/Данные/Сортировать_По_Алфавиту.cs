namespace Секреты
{
	public
	partial
	class
	Данные
	{
		/// <summary>
		/// Сортирует Папки и Записи по алфавиту
		/// </summary>
		public
		void
		Сортировать_По_Алфавиту()
		{
			Папки.Sort(Сортировка_По_Алфавиту);

			foreach (var Папка in Папки)
			{
				Папка.Сортировать_По_Алфавиту();
			}
		}




		private
		static
		int
		Сортировка_По_Алфавиту
		(
			Папка Первая,
			Папка Вторая
		)
		{
			return string.Compare(Первая.Имя, Вторая.Имя, ignoreCase: true);
		}
	}
}
